using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using JournalApp.Data;
using JournalApp.Services;

namespace JournalApp;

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
#endif

        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "journal.db");
        builder.Services.AddSingleton(s => new JournalDatabase(dbPath));
        
        builder.Services.AddSingleton<IJournalService, JournalService>();
        builder.Services.AddSingleton<ISecurityService, SecurityService>();

        return builder.Build();
    }
}