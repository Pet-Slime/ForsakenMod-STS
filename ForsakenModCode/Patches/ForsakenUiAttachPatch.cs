using System.Reflection;
using HarmonyLib;
using Godot;

using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;

using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Patches;

// =====================================================
// UI + GHOUL ATTACH (WORLD LAYER)
// =====================================================
[HarmonyPatch(typeof(NCombatUi), "Activate")]
public static class ForsakenUiAttachPatch
{
    private static readonly FieldInfo? StateField =
        typeof(NCombatUi).GetField("_state", BindingFlags.Instance | BindingFlags.NonPublic);

    [HarmonyPostfix]
    public static void Postfix(NCombatUi __instance)
    {
        var state = StateField?.GetValue(__instance) as CombatState;
        if (state == null)
            return;

        var player = LocalContext.GetMe(state);
        if (player == null)
            return;

        var room = NCombatRoom.Instance;
        if (room == null)
            return;

        // ------------------
        // PREVENT DUPLICATES
        // ------------------
        foreach (var child in room.GetChildren())
        {
            if (child is Node n && n.Name == "GhoulWorld")
                return;
        }

        // ------------------
        // CREATE WORLD ROOT (NO SCENE LOAD)
        // ------------------
        var ghoulRoot = new Node2D();
        ghoulRoot.Name = "GhoulWorld";

        room.AddChild(ghoulRoot);

        // ------------------
        // INIT HELPER
        // ------------------
        GhoulUiHelper.InitWorld(ghoulRoot, player);

        GD.Print("[GHOUL] World UI attached");
    }
}