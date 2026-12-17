using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default.Routing;

namespace Bitbase.Net.Objects.Sockets;

/// <summary>
/// Uses the plain text heartbeat on both public streams.
/// </summary>
internal sealed class BitbasePingQuery : Query<string>
{
    /// <summary>
    /// Expects a plain pong within five seconds.
    /// </summary>
    internal BitbasePingQuery() : base("ping", false, 0)
    {
        RequestTimeout = TimeSpan.FromSeconds(5);
        MessageRouter = MessageRouter.CreateVoid<string>("pong");
    }
}
