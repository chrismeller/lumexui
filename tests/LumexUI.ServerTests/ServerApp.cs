using LumexUI.Extensions;
using LumexUI.ServerTests.App;

using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;

namespace LumexUI.ServerTests;

/// <summary>
/// Hosts the Blazor Server app in App/ and one Chromium for every test in the class.
/// </summary>
public sealed class ServerApp : IAsyncLifetime
{
    private WebApplication? _app;
    private IPlaywright? _playwright;

    public string BaseUrl { get; private set; } = "";

    public IBrowser Browser { get; private set; } = null!;

    public ReceivedValues Received { get; } = new();

    public async ValueTask InitializeAsync()
    {
        // The entry assembly is the test host, so name this one, whose static web assets manifests are needed.
        var builder = WebApplication.CreateBuilder( new WebApplicationOptions
        {
            ApplicationName = typeof( ServerApp ).Assembly.GetName().Name,
            ContentRootPath = AppContext.BaseDirectory,
        } );
        builder.WebHost.UseStaticWebAssets();
        builder.WebHost.UseUrls( "http://127.0.0.1:0" );
        builder.Logging.SetMinimumLevel( LogLevel.Warning );
        builder.Services.AddRazorComponents().AddInteractiveServerComponents();
        builder.Services.AddLumexServices();
        builder.Services.AddSingleton( Received );

        _app = builder.Build();
        _app.UseAntiforgery();
        _app.MapStaticAssets();
        _app.MapRazorComponents<Root>().AddInteractiveServerRenderMode();
        await _app.StartAsync();

        BaseUrl = _app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();

        // Downloads the headless Chromium build this Playwright version expects, if it isn't there yet.
        var exitCode = Microsoft.Playwright.Program.Main( ["install", "--only-shell", "chromium"] );
        if( exitCode != 0 )
        {
            throw new InvalidOperationException( $"`playwright install --only-shell chromium` exited with code {exitCode}." );
        }

        _playwright = await Playwright.CreateAsync();
        Browser = await _playwright.Chromium.LaunchAsync();
    }

    public async ValueTask DisposeAsync()
    {
        if( Browser is not null )
        {
            await Browser.DisposeAsync();
        }

        _playwright?.Dispose();

        if( _app is not null )
        {
            await _app.DisposeAsync();
        }
    }
}
