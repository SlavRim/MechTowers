namespace RimTerritory;

partial class Territory
{
    /// <summary>
    /// Locates <typeparamref name="ThingType"/> things in <see cref="Territory"/> and updates their entered state.<br/>
    /// This approach is for caching.
    /// </summary>
    /// <typeparam name="ThingType"></typeparam>
    /// <param name="Territory"></param>
    /// <param name="ThingRequest"></param>
    /// <param name="TicksDelay"></param>
    public record Locator<ThingType>(Territory Territory, ThingRequest ThingRequest, int TicksDelay = 10)
        where ThingType : Thing
    {
        /// <summary>
        /// Predicate to locate things in pool.
        /// </summary>
        public Predicate<ThingType>? Predicate;
        /// <summary>
        /// Selects pool to locate things in.
        /// </summary>
        public Func<IEnumerable<ThingType>>? PoolSelector;
        /// <summary>
        /// Invokes to set enter state of thing.<br/>
        /// Overrides actual entered state.<br/>
        /// Sets actual state by default.
        /// </summary>
        public Func<ThingType, bool?>? EnteredStateGetter;

        public IEnumerable<ThingType> GridPool()
        {
            if (Territory.Map is not { } map) return Enumerable.Empty<ThingType>();

            return Territory
                .Cells
                // Cells can stick out of the map (e.g. a territory near the map edge) and
                // thingGrid.ThingsListAtFast doesn't validate its argument.
                .Where(cell => cell.InBounds(map))
                .SelectMany(map.thingGrid.ThingsListAtFast)
                // Multi-cell things are present in several cells at once.
                .Distinct()
                .OfType<ThingType>()
                .Where(ThingRequest.Accepts)
                .ToList();
        }

        public IReadOnlyCollection<ThingType> ListerPool()
        {
            if (Territory.Map is not { } map) return Array.Empty<ThingType>();

            return map
                .listerThings
                .ThingsMatching(ThingRequest)
                .OfType<ThingType>()
                .ToList();
        }

        /// <summary>
        /// Locates things in territory cells using <see cref="Predicate"/> and tries to update their enter state by <see cref="EnteredStateGetter"/> predicate.
        /// </summary>
        public void Locate()
        {
            if (Territory.Map is null) return;

            // Snapshot the pool: event handlers may despawn things or change the pool source.
            foreach (var thing in (PoolSelector ?? GridPool).Invoke().ToList())
            {
                // EnteredStateGetter can report a thing entered even when it's not inside,
                // so it has to be evaluated for every thing when it's set.
                if (EnteredStateGetter is null && !Territory.IsInside(thing)) continue;

                if (Predicate?.Invoke(thing) ?? true)
                    Territory.SetEnterState(thing, EnteredStateGetter?.Invoke(thing));
            }

            // GridPool only contains things that are currently inside, so things that left
            // never show up in the pool above. Detect them via the entered things cache.
            foreach (var entered in Territory.EnteredThings.ToArray())
            {
                if (entered is not ThingType thing) continue;
                if (EnteredStateGetter?.Invoke(thing) ?? Territory.IsInside(thing)) continue;

                Territory.SetEnterState(thing, false);
            }
        }

        private int tick;
        /// <summary>
        /// Calls <see cref="Locate"/> every <see cref="TicksDelay"/> ticks.
        /// </summary>
        public void Tick()
        {
            if (Territory is null || Territory.Map is null) return;
            if (++tick < TicksDelay) return;
            tick = 0;

            Locate();
        }
    }
}
