namespace LumexUI.ServerTests;

public sealed class TypingTests( ServerApp app ) : IClassFixture<ServerApp>, IAsyncLifetime
{
    private IBrowserContext _context = null!;
    private IPage _page = null!;
    private HeldConnection _connection = null!;

    public async ValueTask InitializeAsync()
    {
        app.Received.Clear();
        _context = await app.Browser.NewContextAsync( new() { BaseURL = app.BaseUrl } );
        _page = await _context.NewPageAsync();
        _connection = await HeldConnection.AttachAsync( _page );

        // Nothing is prerendered, so an input on the page is an interactive one.
        await _page.GotoAsync( "/" );
        await Expect( Input( "textbox" ) ).ToBeVisibleAsync();
    }

    public async ValueTask DisposeAsync() => await _context.DisposeAsync();

    [Theory]
    [InlineData( "textbox" )]
    [InlineData( "debounced" )]
    [InlineData( "textarea" )]
    [InlineData( "numbox" )]
    public async Task KeepsWhatWasTypedWhileARenderWasOnItsWay( string id )
    {
        var input = Input( id );
        await input.FocusAsync();
        await RenderAsync();

        // The server gets "1", but its render doesn't reach the browser until "2" has been typed.
        _connection.HoldToBrowser();
        await _page.Keyboard.TypeAsync( "1" );
        await app.Received.WaitForAsync( id, "1" );
        _connection.HoldToServer();
        await _page.Keyboard.TypeAsync( "2" );

        _connection.ReleaseToBrowser();
        await Expect( Output( id ) ).ToHaveTextAsync( "1" );
        Assert.Equal( "12", await input.InputValueAsync() );

        _connection.ReleaseToServer();
        await Expect( Output( id ) ).ToHaveTextAsync( "12" );
        Assert.Equal( "12", await input.InputValueAsync() );
    }

    [Fact]
    public async Task KeepsWhatWasTypedUntilTheDebounceElapses()
    {
        await Input( "pending" ).PressSequentiallyAsync( "abc" );
        await RenderAsync();
        Assert.Equal( "abc", await Input( "pending" ).InputValueAsync() );

        // Leaving the input raises its change event, which must not bring the old value back either.
        await Input( "textbox" ).FocusAsync();
        await RenderAsync();
        Assert.Equal( "abc", await Input( "pending" ).InputValueAsync() );
    }

    [Fact]
    public async Task AcceptsTypingBeforeTheInputScriptHasLoaded()
    {
        // The input is interactive as soon as it is rendered, which is before its script has been imported.
        var script = new TaskCompletionSource( TaskCreationOptions.RunContinuationsAsynchronously );
        await _context.RouteAsync( "**/js/components/input.js", async route =>
        {
            await script.Task;
            await route.ContinueAsync();
        } );
        await _page.ReloadAsync();

        await Input( "textbox" ).PressSequentiallyAsync( "abc" );
        await Expect( Output( "textbox" ) ).ToHaveTextAsync( "abc" );

        script.SetResult();
        await _page.Keyboard.TypeAsync( "d" );
        await Expect( Output( "textbox" ) ).ToHaveTextAsync( "abcd" );
        await RenderAsync();
        Assert.Equal( "abcd", await Input( "textbox" ).InputValueAsync() );
    }

    [Fact]
    public async Task KeepsATrailingZeroWhileTypingADecimal()
    {
        await Input( "numbox" ).PressSequentiallyAsync( "1.0" );
        await RenderAsync();
        Assert.Equal( "1.0", await Input( "numbox" ).InputValueAsync() );

        await _page.Keyboard.TypeAsync( "5" );
        await Expect( Output( "numbox" ) ).ToHaveTextAsync( "1.05" );
        Assert.Equal( "1.05", await Input( "numbox" ).InputValueAsync() );
    }

    [Fact]
    public async Task FormatsTheValueOnChange()
    {
        await Input( "on-change" ).PressSequentiallyAsync( "1.50" );
        await _page.Keyboard.PressAsync( "Tab" );

        await Expect( Output( "on-change" ) ).ToHaveTextAsync( "1.5" );
        await Expect( Input( "on-change" ) ).ToHaveValueAsync( "1.5" );
    }

    [Fact]
    public async Task ShowsTheValueTheParentSets()
    {
        // One key at a time: the parent's value replaces the text, so a key typed before it arrives is lost by design.
        await Input( "upper" ).FocusAsync();
        await _page.Keyboard.TypeAsync( "a" );
        await Expect( Input( "upper" ) ).ToHaveValueAsync( "A" );
        await _page.Keyboard.TypeAsync( "b" );
        await Expect( Input( "upper" ) ).ToHaveValueAsync( "AB" );
        await Expect( Output( "upper" ) ).ToHaveTextAsync( "AB" );

        await Input( "textbox" ).PressSequentiallyAsync( "abc" );
        await Expect( Output( "textbox" ) ).ToHaveTextAsync( "abc" );
        await _page.Locator( "#reset" ).ClickAsync();
        await Expect( Input( "textbox" ) ).ToHaveValueAsync( "" );
    }

    private ILocator Input( string id ) => _page.Locator( $"#{id} [data-slot=input]" );

    private ILocator Output( string id ) => _page.Locator( $"#{id} output" );

    /// <summary>
    /// Makes the server render once more. Blazor handles events in order, so everything typed before this has been
    /// handled and rendered once it returns.
    /// </summary>
    private async Task RenderAsync()
    {
        var renders = _page.Locator( "#renders" );
        var next = int.Parse( await renders.InnerTextAsync(), System.Globalization.CultureInfo.InvariantCulture ) + 1;

        // Dispatched rather than clicked, so the focus stays where it is.
        await _page.Locator( "#render" ).DispatchEventAsync( "click" );
        await Expect( renders ).ToHaveTextAsync( next.ToString( System.Globalization.CultureInfo.InvariantCulture ) );
    }
}
