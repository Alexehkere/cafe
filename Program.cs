using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using QuestPDF.Infrastructure;   

namespace MyApp;

class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        
        QuestPDF.Settings.License = LicenseType.Community;

        BuildAvaloniaApp()
            .StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}