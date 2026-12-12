global using static MechTowers.Extensions;

namespace MechTowers;

public static partial class Extensions
{
    public const string LogPrefix = $"[{nameof(MechTowers)}] ";
    public static void DebugMessage(object message, Action<string> logAction = null, Color? color = null)
    {
        logAction ??= Log.Message;
        
        var text = LogPrefix + message;
        if (color.HasValue)
            text = $"<color=#{ColorUtility.ToHtmlStringRGBA(color.Value)}>{text}</color>";

        logAction.Invoke(text);
    }

    public static Func<T, bool> ToFunc<T>(this Predicate<T> predicate) => new(predicate);
    public static bool TryInvoke<T>(this Predicate<T> predicate, T obj) => predicate?.Invoke(obj) ?? true;

    public static void DrawCommandRadius(Pawn pawn)
    {
        var cells = GenRadial.RadialCellsAround(pawn.Position, Pawn_MechanitorTracker.MechCommandRange, false).ToHashSet();

        var selectedDraftedMechs = GetSelectedDraftedMechs(pawn).ToList();

        foreach (var building in pawn.GetActiveBoundBuildings())
            if(selectedDraftedMechs.Any(building.IsLinkedOrAble))
                cells.AddRange(building.Territory.Cells);

        DrawCommandRadius(cells.ToList());
    }
    public static void DrawCommandRadius(List<IntVec3> cells) => GenDraw.DrawFieldEdges(cells ?? new(), Color.white);

    public static bool IsMechanitor(this Pawn pawn, out Pawn_MechanitorTracker mechanitor)
    {
        mechanitor = pawn?.mechanitor;
        return mechanitor is not null;
    }
    public static bool IsMechanitor(this Pawn pawn) => IsMechanitor(pawn, out _);
    public static bool IsPlayerFaction(this Thing thing) => thing?.Faction?.IsPlayer ?? false;

    public static IEnumerable<Pawn> GetSelectedDraftedMechs(Pawn mechanitor) =>
        // Do not use Selector.SelectedPawns here: it clears and repopulates a shared static list on every
        // access, which invalidates enumerators over that list. This method is called from CanCommandTo,
        // which runs while the game is already enumerating the selected pawns (multi-select float menu),
        // causing "Collection was modified; enumeration operation may not execute".
        Find.Selector.SelectedObjectsListForReading
        .OfType<Pawn>()
        .Where(x =>
            x.GetOverseer() == mechanitor &&
            x.Drafted
        );
}