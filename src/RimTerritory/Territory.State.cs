namespace RimTerritory;

partial class Territory
{
    public virtual bool IsEntered(Thing thing) => thing is not null && EnteredThings.Contains(thing);
    public virtual bool IsInside(Thing thing) => thing is not null && IsInsideLocal(thing);
    public virtual bool IsInsideLocal(LocalTargetInfo target) => Map is { } map && IsInside(target.ToTargetInfo(map));
    public virtual bool IsInside(TargetInfo target)
    {
        if (Map is not { } map) return false;
        if (target.Map != map) return false;
        return CellSet.Contains(target.Cell);
    }

    /// <summary>
    /// Sets enter state of some<paramref name="thing"/>.
    /// </summary>
    /// <param name="thing"></param>
    /// <param name="inside"><see langword="null"/> = actual value</param>
    /// <returns></returns>
    public virtual bool SetEnterState(Thing thing, bool? inside = null)
    {
        if (thing is null) return false;
        var result = inside ?? IsInside(thing);
        if (result) TryEnter(thing);
        else TryExit(thing);
        return result;
    }
    protected void TryEnter(Thing thing)
    {
        if (IsEntered(thing))
        {
            CallEvents(EventType.Stay, thing);
            return;
        }
        enteredThings.Add(thing);
        CallEvents(EventType.Enter, thing);
    }

    protected void TryExit(Thing thing)
    {
        if (!IsEntered(thing)) return;
        enteredThings.Remove(thing);
        CallEvents(EventType.Exit, thing);
    }
}
