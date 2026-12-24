namespace MechTowers;

/// <summary>
/// Draws the territory range of a tower while it is being placed.
/// </summary>
public class PlaceWorker_TerritoryPreview : PlaceWorker
{
    // DrawGhost runs every frame, while the cursor usually stays on the same cell, so the cells are cached
    // until the placement changes.
    private ThingDef cachedDef;
    private Map cachedMap;
    private IntVec3 cachedCenter;
    private Rot4 cachedRotation;
    private List<IntVec3>? cachedCells;

    public override void DrawGhost(ThingDef def, IntVec3 center, Rot4 rot, Color ghostCol, Thing thing = null)
    {
        if (def is not BuildingDef building || Find.CurrentMap is not { } map) 
            return;

        if (cachedCells is null ||
            cachedDef != def ||
            cachedMap != map ||
            cachedCenter != center ||
            cachedRotation != rot)
        {
            // Same cells calculation as the built tower uses.
            var centers = GenAdj.OccupiedRect(center, rot, def.size).Cells;
            cachedCells = centers.GetRadialCells(building.Radius).Where(x => x.InBounds(map)).ToList();
            cachedDef = def;
            cachedMap = map;
            cachedCenter = center;
            cachedRotation = rot;
        }

        DrawCommandRadius(cachedCells);
    }
}
