namespace CalendarApp.Services;

public class CalendarStateService
{
    public event Action? OnEventsChanged;

    public void NotifyEventsChanged()
    {
        OnEventsChanged?.Invoke();
    }
}
