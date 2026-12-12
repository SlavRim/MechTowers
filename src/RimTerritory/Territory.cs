namespace RimTerritory;

public abstract partial class Territory : IExposable
{
    public Territory()
    {
        // The backing set can be replaced while loading (Scribe_Collections.Look assigns a new
        // instance), so the proxy has to resolve the current set instead of capturing it once.
        EnteredThings = SetExtensions.AsReadonly(() => enteredThings ??= new HashSet<Thing>());
    }
    public Territory(Thing owner) : this()
    {
        Owner = owner;
    }
    public Territory(Map map) : this()
    {
        this.map = map;
    }

    /// <summary>
    /// Owner of this territory, 
    /// </summary>
    public Thing? Owner { get; }

    protected readonly Map? map;
    /// <summary>
    /// By default Owner map otherwise null or map from constructor.
    /// </summary>
    public virtual Map? Map => Owner?.MapHeld ?? map;

    /// <summary>
    /// By default Owner position otherwise invalid.
    /// </summary>
    public virtual IntVec3 Position => Owner?.Position ?? IntVec3.Invalid;

    protected HashSet<Thing> enteredThings = new();

    /// <summary>
    /// Not guarantees that entered things is inside, controlled by locator.
    /// </summary>
    public IReadOnlySet<Thing> EnteredThings { get; }
    public IReadOnlyCollection<Pawn> EnteredPawns => EnteredThings.OfType<Pawn>().ToArray();

    /// <summary>
    /// Guarantees that entered thing is inside right now.
    /// </summary>
    public IReadOnlyCollection<Thing> EnteredThingsInside => enteredThings.Where(IsInside).ToArray();
    public IReadOnlyCollection<Pawn> EnteredPawnsInside => EnteredThingsInside.OfType<Pawn>().ToArray();

    protected List<IntVec3>? cells;
    protected HashSet<IntVec3>? cellSet;
    /// <summary>
    /// Cached cells of this territory.
    /// </summary>
    public IReadOnlyList<IntVec3> Cells => cells ??= (GetCells().ToList());
    /// <summary>
    /// Cached cells of this territory, optimized for membership checks.
    /// </summary>
    protected HashSet<IntVec3> CellSet => cellSet ??= new HashSet<IntVec3>(Cells);

    /// <summary>
    /// Finds cells of this territory.<br/>
    /// Use <see cref="Cells"/> instead.
    /// </summary>
    protected abstract IEnumerable<IntVec3> GetCells();
    public IReadOnlyList<IntVec3> UpdateCells()
    {
        ClearCells();
        return Cells;
    }
    /// <summary>
    /// Drops cached cells, so they are recalculated on the next access.
    /// </summary>
    protected void ClearCells()
    {
        cells = null;
        cellSet = null;
    }

    /// <summary>
    /// Saves/load entered things cache.
    /// </summary>
    public virtual void ExposeData()
    {
        Scribe_Collections.Look(ref enteredThings, nameof(enteredThings), LookMode.Reference);

        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            // Things that no longer exist are loaded as null references.
            enteredThings ??= new HashSet<Thing>();
            enteredThings.RemoveWhere(thing => thing is null);
        }
    }
}
