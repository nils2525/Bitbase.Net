using Bitbase.Net.Objects.Internal;
using Bitbase.Net.Objects.Models;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Converters.SystemTextJson.MessageHandlers;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace Bitbase.Net.Clients;

/// <summary>
/// Separates command IDs, market channels and plain-text heartbeat replies.
/// </summary>
internal sealed class BitbaseSocketMessageHandler : JsonSocketMessageHandler
{
    /// <inheritdoc />
    public override JsonSerializerOptions Options => BitbaseExchange.SerializerOptions;

    /// <inheritdoc />
    protected override MessageTypeDefinition[] TypeEvaluators { get; } =
    [
        new()
        {
            Fields = [new PropertyFieldReference("id")],
            ForceIfFound = true,
            TypeIdentifierCallback = result => result.FieldValue("id")!
        },
        new()
        {
            Fields = [new PropertyFieldReference("topic")],
            TypeIdentifierCallback = result => result.FieldValue("topic")!
        }
    ];

    /// <summary>
    /// Uses the explicit native market identifier to split batched feeds.
    /// </summary>
    internal BitbaseSocketMessageHandler()
    {
        AddTopicMapping<BitbaseUpdate<BitbaseSpotDepth>>(update => update.Data.Symbol);
        AddTopicMapping<BitbaseUpdate<BitbaseSpotTrade>>(update => update.Data.Symbol);
        AddTopicMapping<BitbaseUpdate<BitbaseFuturesTrade>>(update => update.Data.Symbol);
    }

    /// <inheritdoc />
    protected override string? GetTypeIdentifierNonJson(ReadOnlySpan<byte> data, WebSocketMessageType? webSocketMessageType)
        => data.SequenceEqual("pong"u8) ? "pong" : Encoding.UTF8.GetString(data);
}
