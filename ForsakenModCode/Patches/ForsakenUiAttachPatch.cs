using System.Reflection;
using HarmonyLib;
using Godot;

using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Patches;

// =====================================================
// UI + GHOUL ATTACH
// =====================================================
[HarmonyPatch(typeof(NCombatUi), "Activate")]
public static class ForsakenUiAttachPatch
{
    private static readonly FieldInfo? StateField =
        typeof(NCombatUi).GetField(
            "_state",
            BindingFlags.Instance
            | BindingFlags.NonPublic
        );

    [HarmonyPostfix]
    public static void Postfix(
        NCombatUi __instance)
    {
        var state =
            StateField?.GetValue(
                __instance
            ) as CombatState;

        if (state == null)
            return;

        var player =
            LocalContext.GetMe(state);

        if (player == null)
            return;

        // =====================================================
        // FORSAKEN ONLY
        // =====================================================
            if (!(player.Character is
                    ForsakenMod.ForsakenModCode.Character.ForsakenMod))
            {
                return;
            }

        var room =
            NCombatRoom.Instance;

        if (room == null)
            return;

// =====================================================
// GHOUL WORLD
// =====================================================
        var ghoulRoot =
            room.GetNodeOrNull<Node2D>(
                "GhoulWorld"
            );

        if (ghoulRoot == null)
        {
            ghoulRoot =
                new Node2D
                {
                    Name =
                        "GhoulWorld"
                };

            // -----------------------------------
            // ATTACH TO CREATURE LAYER
            // -----------------------------------
            var playerNode =
                room.GetCreatureNode(
                    player.Creature
                );

            if (playerNode == null)
                return;

            var creatureLayer =
                playerNode.GetParent();

            if (creatureLayer == null)
                return;

            creatureLayer.AddChild(
                ghoulRoot
            );

            GD.Print(
                "[GHOUL] World created"
            );
        }

        GhoulUiHelper.InitWorld(
            ghoulRoot,
            player
        );

        GD.Print(
            "[GHOUL] World initialized"
        );
        // =====================================================
        // RESOURCE UI (Control → combat UI)
        // =====================================================
        if (
            __instance.GetNodeOrNull(
                "ForsakenResourceUI"
            ) == null
        )
        {
            var scene =
                GD.Load<PackedScene>(
                    "res://ForsakenMod/scenes/creature_visuals/forsaken_resource_ui.tscn"
                );

            if (scene == null)
            {
                GD.PrintErr(
                    "[UI] Failed to load ForsakenResourceUI scene"
                );

                return;
            }

            var ui =
                scene.Instantiate<
                    Control>();

            ui.Name =
                "ForsakenResourceUI";

            __instance.AddChild(
                ui
            );

            ForsakenUIHelper.Init(
                ui
            );

            GD.Print(
                "[UI] Resource UI attached + initialized"
            );
        }
    }
}