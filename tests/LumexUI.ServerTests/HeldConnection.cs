namespace LumexUI.ServerTests;

/// <summary>
/// The page's Blazor connection, with each direction held back or released by the test. Holding messages stands in for
/// a slow network without depending on how fast anything runs.
/// </summary>
public sealed class HeldConnection
{
    private readonly Direction _toServer = new();
    private readonly Direction _toBrowser = new();

    public static async Task<HeldConnection> AttachAsync( IPage page )
    {
        var connection = new HeldConnection();
        await page.RouteWebSocketAsync( url => url.Contains( "/_blazor", StringComparison.Ordinal ), socket =>
        {
            var server = socket.ConnectToServer();
            socket.OnMessage( frame => connection._toServer.Pass( () => Send( server, frame ) ) );
            server.OnMessage( frame => connection._toBrowser.Pass( () => Send( socket, frame ) ) );
        } );
        return connection;
    }

    public void HoldToServer() => _toServer.Hold();

    public void ReleaseToServer() => _toServer.Release();

    public void HoldToBrowser() => _toBrowser.Hold();

    public void ReleaseToBrowser() => _toBrowser.Release();

    private static void Send( IWebSocketRoute target, IWebSocketFrame frame )
    {
        if( frame.Binary is { } binary )
        {
            target.Send( binary );
        }
        else
        {
            target.Send( frame.Text! );
        }
    }

    private sealed class Direction
    {
        private readonly Lock _lock = new();
        private readonly Queue<Action> _held = [];
        private bool _holding;

        public void Pass( Action send )
        {
            lock( _lock )
            {
                if( _holding )
                {
                    _held.Enqueue( send );
                }
                else
                {
                    send();
                }
            }
        }

        public void Hold()
        {
            lock( _lock )
            {
                _holding = true;
            }
        }

        public void Release()
        {
            lock( _lock )
            {
                _holding = false;
                while( _held.TryDequeue( out var send ) )
                {
                    send();
                }
            }
        }
    }
}
