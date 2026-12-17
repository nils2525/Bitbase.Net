using Bitbase.Net.Objects.Internal;
using Bitbase.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using System.Text.Json.Serialization;

namespace Bitbase.Net.Converters;

/// <summary>
/// Defines serialization metadata for the public protocols.
/// </summary>
[JsonSerializable(typeof(BitbaseResponse<BitbaseCurrencies>))]
[JsonSerializable(typeof(BitbaseResponse<BitbaseCurrencyNetworks>))]
[JsonSerializable(typeof(BitbaseResponse<BitbaseSpotSymbols>))]
[JsonSerializable(typeof(BitbaseResponse<BitbaseSpotTicker[]>))]
[JsonSerializable(typeof(BitbaseResponse<BitbaseBookTicker[]>))]
[JsonSerializable(typeof(BitbaseResponse<BitbaseFuturesSymbol[]>))]
[JsonSerializable(typeof(BitbaseResponse<BitbaseFuturesSnapshot>))]
[JsonSerializable(typeof(BitbaseUpdate<BitbaseSpotTicker[]>))]
[JsonSerializable(typeof(BitbaseUpdate<BitbaseSpotDepth>))]
[JsonSerializable(typeof(BitbaseUpdate<BitbaseSpotTrade>))]
[JsonSerializable(typeof(BitbaseUpdate<BitbaseFuturesTrade>))]
[JsonSerializable(typeof(BitbaseUpdate<BitbaseFuturesTicker[]>))]
[JsonSerializable(typeof(BitbaseUpdate<BitbaseFuturesAggregate[]>))]
[JsonSerializable(typeof(BitbaseRequest))]
[JsonSerializable(typeof(BitbaseAcknowledgement))]
[JsonSerializable(typeof(Parameters))]
internal partial class BitbaseJsonContext : JsonSerializerContext;
