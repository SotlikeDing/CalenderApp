namespace CalendarApp.Services;

public interface INotificationService
{
    void ScheduleNotification(string title, string body, DateTime scheduledTime);
    void ShowNotification(string title, string body);
}
