using System.Linq;
using SkyCD.SDK.Models;
using SkyCD.Plugin.Sample.Menu.Models;
using SkyCD.SDK.Services;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using SkyCD.SDK.Capabilities.Menu;
using SkyCD.SDK.Localization;
using SkyCD.Plugin.Sample.Menu.Exceptions;
using SkyCD.Plugin.Sample.Menu.Views;

namespace SkyCD.Plugin.Sample.Menu;

public sealed class SampleMenuPlugin : IMenuPluginCapability
{
    public SampleMenuPlugin(ITranslationService registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.RegisterCatalog(new EmbeddedTranslationCatalog(typeof(SampleMenuPlugin).Assembly,
            "SkyCD.Plugin.Sample.Menu.Translations."));
    }

    public IReadOnlyCollection<IPositionedMenuItem> MenuContributions =>
    [
        new PluginMenuItem("sample.menu.example", "Example", "Tools", Order: 100) { Run = (_, _, token) => ExecuteAsync(token) }
    ];

    private static Task ExecuteAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime lifetime)
        {
            return Task.FromException(new SampleMenuDesktopRequiredException());
        }

        var dialog = new NotificationWindow(
            "did you thought that this sample plugin can do something useful? \U0001F609");
        if (lifetime.MainWindow is not null)
        {
            dialog.ShowDialog(lifetime.MainWindow);
        }
        else
        {
            dialog.Show();
        }

        return Task.CompletedTask;
    }
}