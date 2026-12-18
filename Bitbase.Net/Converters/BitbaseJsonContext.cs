using Bitbase.Net.Objects.Internal;
using Bitbase.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using System.Text.Json.Serialization;

namespace Bitbase.Net.Converters;

/// <summary>
/// Defines serialization metadata for the public protocols.
/// </summary>
[JsonSerializable(typeof(BitbaseResponse<BitbaseFundingRatePage>))]
[JsonSerializable(typeof(BitbaseResponse<BitbaseFuturesSymbol>))]
[JsonSerializable(typeof(BitbaseResponse<BitbaseFuturesSnapshot>))]
[JsonSerializable(typeof(BitbaseUpdate<BitbaseFuturesTrade>))]
[JsonSerializable(typeof(BitbaseUpdate<BitbaseFuturesAggregate>))]
[JsonSerializable(typeof(BitbaseRequest))]
[JsonSerializable(typeof(BitbaseAcknowledgement))]
[JsonSerializable(typeof(Parameters))]
internal partial class BitbaseJsonContext : JsonSerializerContext;
