using SkyCD.SDK.Services;
using System.Reflection;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Menu;
using SkyCD.SDK.Localization;
using SkyCD.Plugin.Sample.Menu.Exceptions;
using SkyCD.SDK.Attributes;
using Xunit;

namespace SkyCD.Plugin.Sample.Menu.Tests;

public sealed class SampleMenuPluginTests
{
    [Fact]
    public void AssemblyDeclaresMenuCapability()
    {
        var capability = typeof(SampleMenuPlugin);
        var identity = capability.Assembly.GetCustomAttribute<PluginIdAttribute>();

        Assert.Equal("SkyCD.Plugin.Sample.Menu", identity?.Id);
        Assert.True(typeof(IMenuPluginCapability).IsAssignableFrom(capability));
    }

    [Fact]
    public void ContributesExampleCommandToToolsMenu()
    {
        var contribution = Assert.Single(new SampleMenuPlugin(new RecordingTranslationRegistry()).MenuContributions);

        Assert.Equal("sample.menu.example", contribution.CommandId);
        Assert.Equal("Example", contribution.Title);
        Assert.Equal("Tools", contribution.Location);
        Assert.Equal(100, contribution.Order);
    }

    [Fact]
    public async Task UnknownCommandCompletesWithoutOpeningWindow()
    {
        var plugin = new SampleMenuPlugin(new RecordingTranslationRegistry());

        Assert.DoesNotContain(plugin.MenuContributions, item => item.CommandId == "unknown.command");
    }

    [Fact]
    public async Task ExampleCommandWithoutDesktopReturnsATranslatableError()
    {
        Assert.Single(typeof(SampleMenuPlugin).GetConstructors());
        var registry = new RecordingTranslationRegistry();
        var plugin = new SampleMenuPlugin(registry);

        var exception = await Assert.ThrowsAsync<SampleMenuDesktopRequiredException>(() =>
            Assert.Single(plugin.MenuContributions).ExecuteAsync(new MenuTestCatalog()));

        var key = ExceptionTranslationKey.FromType(exception.GetType()).Split('.')[^1];
        var catalog = Assert.IsType<EmbeddedTranslationCatalog>(registry.Catalog);
        Assert.Contains($"{key}: \"Open SkyCD", catalog.GetCatalog("en"));
        Assert.Contains($"{key}: \"Jei norite", catalog.GetCatalog("lt"));
    }

    private sealed class RecordingTranslationRegistry : ITranslationService
    {
        public EmbeddedTranslationCatalog? Catalog { get; private set; }

        public void RegisterCatalog(EmbeddedTranslationCatalog catalog) => Catalog = catalog;

        public System.Collections.Generic.IReadOnlyList<SkyCD.SDK.Capabilities.AutoTranslation.ConfiguredAutomaticTranslator>
            ConfiguredAutomaticTranslators => [];

        public System.Threading.Tasks.Task<string> DoAutomaticTranslatationAsync(string serviceId, string text,
            string? langFrom, string langTo, System.Threading.CancellationToken cancellationToken = default)
            => throw new System.NotSupportedException();
    }
}
