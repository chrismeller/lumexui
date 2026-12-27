using System.Collections.Concurrent;

namespace LumexUI.ServerTests.App;

/// <summary>
/// The values the inputs have reported to the server, so a test can wait for one whose render it is holding back.
/// </summary>
public sealed class ReceivedValues
{
    private readonly ConcurrentDictionary<(string Input, string? Value), TaskCompletionSource> _received = new();

    public void Add( string input, string? value ) => Get( input, value ).TrySetResult();

    public Task WaitForAsync( string input, string? value ) => Get( input, value ).Task.WaitAsync( TimeSpan.FromSeconds( 30 ) );

    public void Clear() => _received.Clear();

    private TaskCompletionSource Get( string input, string? value ) =>
        _received.GetOrAdd( (input, value), _ => new( TaskCreationOptions.RunContinuationsAsynchronously ) );
}
