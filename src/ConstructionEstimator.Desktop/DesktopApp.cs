using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;

namespace ConstructionEstimator.Desktop;

public sealed partial class DesktopApp : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var window = new MainWindow();
            desktop.MainWindow = window;
            if (desktop.Args?.Contains("--smoke-test", StringComparer.Ordinal) == true)
            {
                window.Closed += (_, _) => Console.WriteLine("Desktop shell started and closed successfully.");
                window.Opened += (_, _) => Dispatcher.UIThread.Post(window.Close, DispatcherPriority.Background);
            }
        }

        base.OnFrameworkInitializationCompleted();
    }
}
