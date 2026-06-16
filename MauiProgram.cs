using Microsoft.Extensions.Logging;
using CalendarApp.Data;
using CalendarApp.Services;

namespace CalendarApp;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
			});

		builder.Services.AddMauiBlazorWebView();

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

        builder.Services.AddDbContext<CalendarDbContext>();
        builder.Services.AddScoped<PairingService>();
        
        // Supabase registration (Use your own URL and Key)
        var supabaseUrl = "https://qihuefdczwopvwzfxlri.supabase.co/rest/v1/";
        var supabaseKey = "sb_secret_xdFaztW0qfsQMiaLob1BSw_9ucqDqpk";
        builder.Services.AddSingleton(provider => new Supabase.Client(supabaseUrl, supabaseKey));
        
        builder.Services.AddScoped<SyncService>();
        builder.Services.AddScoped<BackupService>();
        builder.Services.AddScoped<CalendarStateService>();

#if WINDOWS
        builder.Services.AddSingleton<INotificationService, CalendarApp.Platforms.Windows.WindowsNotificationService>();
#elif ANDROID
        builder.Services.AddSingleton<INotificationService, CalendarApp.Platforms.Android.AndroidNotificationService>();
#endif

        var app = builder.Build();

        // Ensure database is created
        var logFile = "startup_log.txt";
        try 
        {
            File.WriteAllText(logFile, $"Startup at {DateTime.Now}\n");
            using (var scope = app.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<CalendarDbContext>();
                File.AppendAllText(logFile, "Initializing database...\n");
                dbContext.Database.EnsureCreated();
                File.AppendAllText(logFile, "Database initialized successfully.\n");
            }
        }
        catch (Exception ex)
        {
            File.AppendAllText(logFile, $"FATAL ERROR: {ex.Message}\n{ex.StackTrace}\n");
        }

		return app;
	}
}
