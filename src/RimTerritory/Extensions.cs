namespace RimTerritory;

public static class Extensions
{
    /// <summary>
    /// Cells within the <paramref name="radius"/> of any of the <paramref name="centers"/>.
    /// </summary>
    public static HashSet<IntVec3> GetRadialCells(this IEnumerable<IntVec3> centers, float radius)
    {
        var cells = new HashSet<IntVec3>();
        foreach (var center in centers)
            cells.UnionWith(GenRadial.RadialCellsAround(center, radius, true));
        return cells;
    }
}