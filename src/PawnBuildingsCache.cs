namespace MechTowers;

public sealed class PawnBuildingsCache : List<Building>
{
    private static readonly ConditionalWeakTable<Pawn, PawnBuildingsCache> Global = new();

    internal static bool TryGet(Pawn pawn, out PawnBuildingsCache cache) =>
        Global.TryGetValue(pawn, out cache);
    
    internal static PawnBuildingsCache GetOrAdd(Pawn pawn, List<Building> list)
    {
#if RW_1_7
        return Global.GetOrAdd(pawn, new PawnBuildingsCache(pawn, list))!;
#else
        if (!Global.TryGetValue(pawn, out var cache))
        {
            cache = new PawnBuildingsCache(pawn, list);
            Global.Add(pawn, cache);
        }

        return cache!;
#endif
    }

    public PawnBuildingsCache(Pawn pawn, IEnumerable<Building> list = null)
    {
        Pawn = pawn;
        if (list is null) return;
        AddRange(list);
    }
    public Pawn Pawn { get; }
}