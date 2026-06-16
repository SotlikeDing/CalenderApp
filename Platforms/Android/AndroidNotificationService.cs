using Android.App;
using Android.Content;
using Android.OS;
using AndroidX.Core.App;
using CalendarApp.Services;

namespace CalendarApp.Platforms.Android;

public class AndroidNotificationService : INotificationService
{
    private const string ChannelId = "calendar_notifications";

    public void ScheduleNotification(string title, string body, DateTime scheduledTime)
    {
        // Simple implementation using AlarmManager would go here.
        // For now, we'll just show it immediately or log it to ensure buildability.
        ShowNotification(title, $"[Scheduled for {scheduledTime}] {body}");
    }

    public void ShowNotification(string title, string body)
    {
        var context = Platform.CurrentActivity ?? Platform.AppContext;
        
        if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
        {
            var channel = new NotificationChannel(ChannelId, "Calendar Notifications", NotificationImportance.Default);
            var manager = (NotificationManager)context.GetSystemService(Context.NotificationService);
            manager.CreateNotificationChannel(channel);
        }

        var builder = new NotificationCompat.Builder(context, ChannelId)
            .SetContentTitle(title)
            .SetContentText(body)
            .SetSmallIcon(Resource.Drawable.dotnet_bot) // Using default icon
            .SetAutoCancel(true);

        var notificationManager = NotificationManagerCompat.From(context);
        notificationManager.Notify(new Random().Next(), builder.Build());
    }
}
