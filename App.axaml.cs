using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace PngToJpegConverter;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var window = new MainWindow();
            desktop.MainWindow = window;
            if (desktop.Args is ["--self-test"])
            {
                window.Opened += async (_, _) =>
                {
                    try
                    {
                        await window.RunSelfTestAsync();
                        desktop.Shutdown(0);
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine(ex);
                        desktop.Shutdown(1);
                    }
                };
            }
        }

        base.OnFrameworkInitializationCompleted();
    }
}
