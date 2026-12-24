namespace RimTerritory;

partial class Territory
{
    public partial class Radial : Territory
    {
        public Radial(Thing owner, float radius) : base(owner) 
        {
            Radius = radius;
        }
        public Radial(Map map, IntVec2 size, float radius) : base(map) 
        {
            Radius = radius;
            this.size = size;
        }

        public virtual float Radius
        {
            get;
            set
            {
                if (Math.Abs(field - value) < 0.001f) return;
                field = value;
                // Cached cells depend on the radius.
                ClearCells();
            }
        }

        private readonly IntVec2 size;
        /// <summary>
        /// The size of center. Rotated with the owner, since a rotated owner occupies a rotated area.
        /// </summary>
        public virtual IntVec2 Size
        {
            get
            {
                if (Owner is null) return size;
                var occupied = Owner.OccupiedRect();
                return new IntVec2(occupied.Width, occupied.Height);
            }
        }

        protected override IEnumerable<IntVec3> GetCells() => Centers().GetRadialCells(Radius);

        /// <summary>
        /// Cells occupied by the center of this territory.
        /// </summary>
        protected virtual IEnumerable<IntVec3> Centers() =>
            Owner is null
            ? new CellRect(Position.x, Position.z, Size.x, Size.z).Cells
            : Owner.OccupiedRect().Cells;
    }
}
