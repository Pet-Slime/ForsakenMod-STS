using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Combat;
using ForsakenMod.ForsakenModCode.Ghouls.Visuals;

namespace ForsakenMod.ForsakenModCode.Patches;

[HarmonyPatch(typeof(NCreature), "_Ready")]
public static class GhoulVisualPatch
{
    [HarmonyPostfix]
    public static void Postfix([HarmonyArgument(0)] object instanceObj)
    {
        var instance = instanceObj as NCreature;
        if (instance == null)
            return;

        if (instance.Entity == null || !instance.Entity.IsPlayer)
            return;

        if (instance.GetNodeOrNull<NGhoulManager>("GhoulManager") != null)
            return;

        var manager = new NGhoulManager
        {
            Name = "GhoulManager"
        };

        instance.AddChild(manager);
        manager.Initialize(instance.Entity);
    }
}