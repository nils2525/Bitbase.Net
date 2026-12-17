using Bitbase.Net.Objects.Internal;
using CryptoExchange.Net;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;

namespace Bitbase.Net.Objects.Sockets;

/// <summary>
/// Matches one acknowledgement for the entire subscription batch.
/// </summary>
internal sealed class BitbaseQuery : Query<BitbaseAcknowledgement>
{
    private BitbaseQuery(BitbaseRequest request) : base(request, false)
    {
        MessageRouter = MessageRouter.CreateForQuery<BitbaseAcknowledgement>(request.Id, HandleResponse);
    }

    /// <summary>
    /// Allocates a new correlation ID on every subscribe, reconnect and unsubscribe.
    /// </summary>
    internal BitbaseQuery(string method, string[] topics) : this(new BitbaseRequest
    {
        Id = ExchangeHelpers.NextId().ToString(),
        Method = method,
        Topics = topics
    })
    { }

    private static CallResult<BitbaseAcknowledgement> HandleResponse(SocketConnection connection, DateTime time, string? original, BitbaseAcknowledgement response)
        => response.Code == 0
            ? CallResult.Ok(response, original)
            : CallResult.Fail<BitbaseAcknowledgement>(new ServerError(response.Code, ErrorInfo.Unknown with { Message = response.Message }));
}
