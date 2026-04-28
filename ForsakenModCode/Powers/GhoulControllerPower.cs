using System.Linq;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Extensions;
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

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class GhoulControllerPower : ForsakenModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public GhoulInstance? ActiveGhoul;

    // -----------------------------
    // VISUAL
    // -----------------------------
    private Node2D? _ghoulNode;

    private void SpawnGhoulVisual()
    {
        if (_ghoulNode != null && GodotObject.IsInstanceValid(_ghoulNode))
            return;

        var room = NCombatRoom.Instance;
        if (room == null)
            return;

        var ownerNode = room.GetCreatureNode(this.Owner);
        if (ownerNode == null)
            return;

        var texture = PreloadManager.Cache.GetTexture2D(
            "ghoul.png".ImagePath()
        );

        if (texture == null)
        {
            GD.PrintErr("[Forsaken] FAILED TO LOAD GHOUL TEXTURE");
            return;
        }

        var sprite = new Sprite2D
        {
            Texture = texture,
            GlobalPosition = ownerNode.GlobalPosition + new Vector2(120, -40)
        };

        room.CombatVfxContainer.AddChild(sprite);

        _ghoulNode = sprite;
    }

    private void RemoveGhoulVisual()
    {
        if (_ghoulNode != null && GodotObject.IsInstanceValid(_ghoulNode))
        {
            _ghoulNode.QueueFree();
        }

        _ghoulNode = null;
    }

    // -------------------------------------------------
    // CHANNEL (Raise behavior)
    // -------------------------------------------------
    public async Task ChannelGhoul(GhoulInstance newGhoul, PlayerChoiceContext ctx)
    {
        // Replace existing → trigger immediately
        if (ActiveGhoul != null)
        {
            await TriggerGhoul(ctx, ActiveGhoul);
            RemoveGhoulVisual();

            await PowerCmd.Remove<GhoulControllerPower>(this.Owner);
        }

        ActiveGhoul = newGhoul;

        // Sync stacks for UI/power display
        this.SetAmount(newGhoul.Stacks);

        SpawnGhoulVisual();
    }

    // -------------------------------------------------
    // PUBLIC TRIGGER
    // -------------------------------------------------
    public async Task TriggerActiveGhoul(PlayerChoiceContext ctx)
    {
        if (ActiveGhoul == null || this.Owner == null)
            return;

        await TriggerGhoul(ctx, ActiveGhoul);

        ActiveGhoul = null;

        RemoveGhoulVisual();

        await PowerCmd.Remove<GhoulControllerPower>(this.Owner);
    }

    // -------------------------------------------------
    // INTERNAL EXECUTION
    // -------------------------------------------------
    private async Task TriggerGhoul(PlayerChoiceContext ctx, GhoulInstance ghoul)
    {
        var combatState = this.CombatState;
        if (combatState == null || this.Owner == null)
            return;

        var enemies = combatState
            .GetOpponentsOf(this.Owner)
            .Where(e => e.IsHittable)
            .ToList();

        if (enemies.Count == 0)
            return;

        bool isAoE = this.Owner.HasPower<CorpseExplodePower>();

        // ✅ AoE version
        if (isAoE)
        {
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

            return;
        }

        // ✅ Single target version
        var runState = IRunState.GetFrom(enemies.Append(this.Owner));
        var target = runState.Rng.CombatTargets.NextItem(enemies);

        await CreatureCmd.Damage(
            ctx,
            target,
            ghoul.Stacks,
            ValueProp.Unpowered,
            this.Owner
        );
    }

    // -------------------------------------------------
    // HELPERS
    // -------------------------------------------------
    public async Task<decimal> ConsumeGhoulAsync()
    {
        if (ActiveGhoul == null || this.Owner == null)
            return 0;

        var stacks = ActiveGhoul.Stacks;

        ActiveGhoul = null;

        RemoveGhoulVisual();

        await PowerCmd.Remove<GhoulControllerPower>(this.Owner);

        return stacks;
    }

    public decimal GetGhoulStacks()
    {
        return ActiveGhoul?.Stacks ?? 0;
    }

    public async Task ConsumeWithoutTrigger(PlayerChoiceContext ctx)
    {
        if (ActiveGhoul == null || this.Owner == null)
            return;

        ActiveGhoul = null;

        RemoveGhoulVisual();

        await PowerCmd.Remove<GhoulControllerPower>(this.Owner);
    }

    // -------------------------------------------------
    // END OF TURN
    // -------------------------------------------------
    public override async Task AfterTurnEnd(PlayerChoiceContext ctx, CombatSide side)
    {
        if (side != CombatSide.Player)
            return;

        if (this.Owner == null || this.Owner.IsDead)
            return;

        if (ActiveGhoul == null)
            return;

        await TriggerActiveGhoul(ctx);
    }

    // -------------------------------------------------
    // CLEANUP
    // -------------------------------------------------
    public override Task AfterRemoved(Creature oldOwner)
    {
        RemoveGhoulVisual();
        return Task.CompletedTask;
    }
}