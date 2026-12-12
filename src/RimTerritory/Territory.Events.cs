namespace RimTerritory;

partial class Territory
{
    public delegate void EventDelegate<in T>(T thing) where T : Thing;

    public virtual void CallEvents(EventType type, Thing thing)
    {
        void Execute<T>(Events<T> events) where T : Thing => events.Invoke(type, thing);
        Execute(ThingEvents);
        Execute(PawnEvents);
#if DEBUG
        if (thing is not Pawn pawn || type is EventType.Stay) return;
        var typeString = ("" + type).ToLower();
        Log.Message($"{pawn.NameFullColored} {typeString} {Position}");
#endif
    }

    public virtual Events<Thing> ThingEvents { get; } = new();
    public virtual Events<Pawn> PawnEvents { get; } = new();

    public class Events<ThingType>
        where ThingType : Thing
    {
        public event EventDelegate<ThingType>? OnEnter, OnStay, OnExit;
        public EventDelegate<ThingType>? Get(EventType type) => type switch
        {
            EventType.Enter => OnEnter,
            EventType.Stay => OnStay,
            _ => OnExit
        };
        public void Invoke(EventType type, Thing thing) => InvokeEventSafely(Get(type), type, thing);
        private static void InvokeEventSafely(EventDelegate<ThingType>? @event, EventType type, Thing thing)
        {
            // Having no subscribers is normal, so don't let the null delegate throw.
            if (@event is null) return;
            if (thing is not ThingType typedThing) return;
            try
            {
                @event.Invoke(typedThing);
            }
            catch (Exception exception)
            {
                // Don't let a broken handler break the caller (ticking), but don't hide it either.
                Log.Error($"[RimTerritory] Exception in {type} event handler for {thing}: {exception}");
            }
        }
    }
}
