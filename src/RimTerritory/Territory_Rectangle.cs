namespace RimTerritory;

partial class Territory
{
    public partial class Rectangle : Territory
    {
        public Rectangle(Thing owner, float distance) : base(owner)
        {
            Adjust(Mathf.RoundToInt(distance));
        }
        public Rectangle(Thing owner, IntVec2? maxAdjustment = null, IntVec2? minAdjustment = null) : base(owner)
        {
            MaxAdjustment = maxAdjustment ?? IntVec2.Zero;
            MinAdjustment = minAdjustment ?? IntVec2.Zero;
        }

        public Rectangle(Map map, CellRect rect) : base(map)
        {
            Rect = rect;
        }

        /// <summary>
        /// Center of the rectangle.
        /// </summary>
        public override IntVec3 Position => Rect.CenterCell;

        public IntVec2 MaxAdjustment { get; protected set; }
        public IntVec2 MinAdjustment { get; protected set; }
        public void Adjust(int distance)
        {
            IntVec2 distanceVec = new(distance, distance);
            MaxAdjustment += distanceVec;
            MinAdjustment += distanceVec;

            // Keep the rect lazy for owner-based rectangles: it is regenerated from the owner
            // (and the accumulated adjustments) on demand, which also keeps it correct when the
            // territory is created before the owner is spawned.
            if (rect.HasValue)
            {
                if (Owner is not null)
                {
                    rect = GenerateRect();
                }
                else
                {
                    var adjusted = rect.Value;
                    adjusted.minX -= distance;
                    adjusted.maxX += distance;
                    adjusted.minZ -= distance;
                    adjusted.maxZ += distance;
                    rect = adjusted;
                }
            }

            ClearCells();
        }
        public virtual IntVec2 Size => new (Rect.Width, Rect.Height);

        public virtual CellRect GenerateRect()
        {
            var newRect = Owner is null ? rect.GetValueOrDefault() : GenAdj.OccupiedRect(Owner);
            newRect.minX -= MinAdjustment.x;
            newRect.minZ -= MinAdjustment.z;
            newRect.maxX += MaxAdjustment.x;
            newRect.maxZ += MaxAdjustment.z;
            return newRect;
        }
        public virtual CellRect Rect
        {
            get
            {
                if (rect.HasValue || Owner is null) return rect.GetValueOrDefault();
                return rect ??= GenerateRect();
            }
            set
            {
                rect = value;
                ClearCells();
            }
        }
        protected CellRect? rect;

        protected override IEnumerable<IntVec3> GetCells() => Rect.Cells;
    }
}
