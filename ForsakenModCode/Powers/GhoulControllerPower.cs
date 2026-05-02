using System.Linq;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Extensions;
using ForsakenMod.ForsakenModCode.Helpers;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class GhoulControllerPower : ForsakenModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public GhoulInstance? ActiveGhoul;

    private Node2D? _ghoulNode;

    // -------------------------------------------------
    // SPAWN VISUAL
    // -------------------------------------------------
    private void SpawnGhoulVisual()
    {
        var room = NCombatRoom.Instance;
        if (room == null)
            return;

        var ownerNode = room.GetCreatureNode(this.Owner);
        if (ownerNode == null)
            return;

        var texture = PreloadManager.Cache.GetTexture2D("ghoul.png".ImagePath());
        if (texture == null)
        {
            GD.PrintErr("[Forsaken] Missing ghoul.png");
            return;
        }

        var sprite = new Sprite2D
        {
            Texture = texture,
            GlobalPosition = ownerNode.GlobalPosition + new Vector2(160, -80),
            Scale = new Vector2(0.5f, 0.5f),
            Modulate = new Color(1, 1, 1, 0)
        };

        room.CombatVfxContainer.AddChild(sprite);

        var tween = sprite.CreateTween();

        tween.TweenProperty(sprite, "scale", Vector2.One, 0.15f)
            .SetTrans(Tween.TransitionType.Back)
            .SetEase(Tween.EaseType.Out);

        tween.TweenProperty(sprite, "modulate:a", 1f, 0.15f);

        _ghoulNode = sprite;
    }

    // -------------------------------------------------
    // ANIMATED ATTACK (DASH → HIT → FADE)
    // -------------------------------------------------
    private async Task AnimateGhoulAttack(
        PlayerChoiceContext ctx,
        GhoulInstance ghoul,
        Creature? target,
        bool triggerDamage)
    {
        if (_ghoulNode == null || !GodotObject.IsInstanceValid(_ghoulNode))
            return;

        var room = NCombatRoom.Instance;

        Vector2 end = _ghoulNode.GlobalPosition + new Vector2(200, 0);
        NCreature? targetNode = null;

        if (target != null && room != null)
        {
            targetNode = room.GetCreatureNode(target);
            if (targetNode != null)
                end = targetNode.GlobalPosition;
        }

        // ----------------------------
        // DASH
        // ----------------------------
        var dashTween = _ghoulNode.CreateTween();

        dashTween.TweenProperty(_ghoulNode, "global_position", end, 0.28f)
            .SetTrans(Tween.TransitionType.Cubic)
            .SetEase(Tween.EaseType.In);

        await _ghoulNode.ToSignal(dashTween, Tween.SignalName.Finished);

        // ----------------------------
        // IMPACT (damage fires HERE)
        // ----------------------------
        if (triggerDamage)
        {
            var combat = this.Owner.CombatState;
            if (combat == null)
                return;

            bool isAoE = this.Owner.HasPower<CorpseExplodePower>();

            var enemies = combat
                .GetOpponentsOf(this.Owner)
                .Where(e => e.IsHittable)
                .ToList();

            if (isAoE)
            {
                // ------------------
                // AOE DAMAGE
                // ------------------
                foreach (var enemy in enemies)
                {
                    await CreatureCmd.Damage(
                        ctx,
                        enemy,
                        ghoul.Stacks,
                        ValueProp.Unpowered,
                        this.Owner
                    );
                }
            }
            else if (target != null)
            {
                // ------------------
                // SINGLE TARGET
                // ------------------
                await CreatureCmd.Damage(
                    ctx,
                    target,
                    ghoul.Stacks,
                    ValueProp.Unpowered,
                    this.Owner
                );
            }
        }

        // Enemy flash
        if (targetNode != null)
        {
            var hitTween = targetNode.CreateTween();

            hitTween.TweenProperty(targetNode, "modulate", new Color(2f, 0.4f, 0.4f), 0.05f);
            hitTween.TweenProperty(targetNode, "modulate", Colors.White, 0.1f);
        }

        // ----------------------------
        // EXPLODE / FADE
        // ----------------------------
        var fadeTween = _ghoulNode.CreateTween();

        fadeTween.TweenProperty(_ghoulNode, "scale", new Vector2(1.2f, 1.2f), 0.08f);
        fadeTween.TweenProperty(_ghoulNode, "modulate:a", 0f, 0.18f);

        await _ghoulNode.ToSignal(fadeTween, Tween.SignalName.Finished);

        _ghoulNode.QueueFree();
        _ghoulNode = null;
    }

    // -------------------------------------------------
    // CHANNEL (CREATE / REPLACE GHOUL)
    // -------------------------------------------------
    public async Task ChannelGhoul(GhoulInstance newGhoul, PlayerChoiceContext ctx)
    {
        if (ActiveGhoul != null)
        {
            await ResolveGhoulExit(ctx, ActiveGhoul, true);
        }

        ActiveGhoul = newGhoul;
        this.SetAmount(newGhoul.Stacks);

        SpawnGhoulVisual();
    }

    // -------------------------------------------------
    // END TURN AUTO TRIGGER
    // -------------------------------------------------
    public override async Task AfterTurnEnd(PlayerChoiceContext ctx, CombatSide side)
    {
        if (side != CombatSide.Player)
            return;

        if (ActiveGhoul == null)
            return;

        await ResolveGhoulExit(ctx, ActiveGhoul, true);
    }

    // -------------------------------------------------
    // MANUAL TRIGGER
    // -------------------------------------------------
    public async Task TriggerWithDamage(PlayerChoiceContext ctx)
    {
        if (ActiveGhoul == null)
            return;

        await ResolveGhoulExit(ctx, ActiveGhoul, true);
    }

    // -------------------------------------------------
    // CONSUME (NO DAMAGE)
    // -------------------------------------------------
    public async Task ConsumeWithoutTrigger()
    {
        if (ActiveGhoul == null)
            return;

        await ResolveGhoulExit(
            new ThrowingPlayerChoiceContext(),
            ActiveGhoul,
            false
        );
    }

    // -------------------------------------------------
    // CORE EXIT
    // -------------------------------------------------
    private async Task ResolveGhoulExit(
        PlayerChoiceContext ctx,
        GhoulInstance ghoul,
        bool triggerDamage)
    {
        var player = this.Owner.Player;
        if (player == null)
            return;

        var combatState = this.Owner.CombatState;

        Creature? target = null;

        // ----------------------------
        // Determine target (NO DAMAGE HERE)
        // ----------------------------
        if (triggerDamage && combatState != null)
        {
            var enemies = combatState
                .GetOpponentsOf(this.Owner)
                .Where(e => e.IsHittable)
                .ToList();

            if (enemies.Count > 0)
            {
                bool isAoE = this.Owner.HasPower<CorpseExplodePower>();

                if (!isAoE)
                {
                    var runState = IRunState.GetFrom(enemies.Append(this.Owner));
                    target = runState.Rng.CombatTargets.NextItem(enemies);
                }
                else
                {
                    target = enemies.First(); // visual direction only
                }
            }
        }

        // ----------------------------
        // CORPSE PILE (always happens)
        // ----------------------------
        if (combatState != null)
        {
            await CorpsePileHelper.AddOrStack(
                ctx,
                player,
                combatState,
                1
            );
        }

        // ----------------------------
        // ANIMATION + DAMAGE TIMING
        // ----------------------------
        await AnimateGhoulAttack(ctx, ghoul, target, triggerDamage);

        // ----------------------------
        // RESET STATE
        // ----------------------------
        ActiveGhoul = null;
        this.SetAmount(0);
    }

    // -------------------------------------------------
    // READ
    // -------------------------------------------------
    public decimal GetGhoulStacks()
    {
        return ActiveGhoul?.Stacks ?? 0;
    }

    // -------------------------------------------------
    // CLEANUP
    // -------------------------------------------------
    public override Task AfterRemoved(Creature oldOwner)
    {
        if (_ghoulNode != null && GodotObject.IsInstanceValid(_ghoulNode))
            _ghoulNode.QueueFree();

        _ghoulNode = null;

        return Task.CompletedTask;
    }
}