using System.Reflection.Emit;

namespace MechTowers;

[Harmony]
public static partial class Patches
{
    [HarmonyPatch(typeof(Pawn_MechanitorTracker), nameof(get_TotalBandwidth)), HarmonyPostfix]
    public static void get_TotalBandwidth(Pawn_MechanitorTracker __instance, ref int __result)
    {
        var pawn = __instance.Pawn;
        var bandwidth = pawn.GetBoundBandwidth();
        __result += bandwidth;
    }

    // Patch the mech-aware range check rather than Pawn_MechanitorTracker.CanCommandTo, which does not know
    // which mech is being ordered. The game evaluates this check repeatedly (float menus, multi-pawn goto
    // destination search), so MechOrder only posts its messages on an actual player click.
    [HarmonyPatch(typeof(MechanitorUtility), nameof(InMechanitorCommandRange)), HarmonyPostfix]
    public static void InMechanitorCommandRange(Pawn mech, LocalTargetInfo target, ref bool __result)
    {
        if (__result) return;
        if (mech?.GetOverseer() is not { } overseer || mech.MapHeld != overseer.MapHeld) return;

        // Resolve the order for the whole selected group the mech belongs to (link limits apply to the group).
        var mechs = GetSelectedDraftedMechs(overseer).ToList();
        if (!mechs.Contains(mech))
            mechs = new() { mech };

        MechOrder order = new(mechs, target);
        __result = order.AllowedFor(overseer).Handle();
    }

    [HarmonyPatch(typeof(Pawn_MechanitorTracker), nameof(DrawCommandRadius)), HarmonyPrefix]
    public static bool DrawCommandRadius(Pawn_MechanitorTracker __instance)
    {
        var mechanitor = __instance;
        var pawn = __instance.pawn;

        if (!pawn.Spawned || !mechanitor.AnySelectedDraftedMechs)
            return false;

        Extensions.DrawCommandRadius(pawn);

        return false;
    }
}