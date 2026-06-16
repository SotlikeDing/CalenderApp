using CommunityToolkit.WinUI.Notifications;
using CalendarApp.Services;

namespace CalendarApp.Platforms.Windows;

public class WindowsNotificationService : INotificationService
{
    public void ScheduleNotification(string title, string body, DateTime scheduledTime)
    {
        new ToastContentBuilder()
            .AddText(title)
            .AddText(body)
            .Schedule(scheduledTime);
    }

    public void ShowNotification(string title, string body)
    {
        new ToastContentBuilder()
            .AddText(title)
            .AddText(body)
            .Show();
    }
}
