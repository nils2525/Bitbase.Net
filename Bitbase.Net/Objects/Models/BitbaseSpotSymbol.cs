using System.Text.Json;
using System.Text.Json.Serialization;

namespace Bitbase.Net.Objects.Models;

/// <summary>
/// Describes a spot market and its native precision.
/// </summary>
public sealed class BitbaseSpotSymbol
{
    /// <summary>
    /// [<c>id</c>] Identifies the market.
    /// </summary>
    [JsonPropertyName("id")]
    public long Id { get; init; }

    /// <summary>
    /// [<c>symbol</c>] Gives the native market code.
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string Symbol { get; init; } = default!;

    /// <summary>
    /// [<c>displayName</c>] Gives the display name.
    /// </summary>
    [JsonPropertyName("displayName")]
    public string DisplayName { get; init; } = default!;

    /// <summary>
    /// [<c>type</c>] Identifies the product.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = default!;

    /// <summary>
    /// [<c>state</c>] Gives its listing state.
    /// </summary>
    [JsonPropertyName("state")]
    public required string State { get; init; } = default!;

    /// <summary>
    /// [<c>stateTime</c>] Gives the start of this state.
    /// </summary>
    [JsonPropertyName("stateTime")]
    public DateTime? StateTime { get; init; }

    /// <summary>
    /// [<c>tradingEnabled</c>] Indicates trading availability.
    /// </summary>
    [JsonPropertyName("tradingEnabled")]
    public bool TradingEnabled { get; init; }

    /// <summary>
    /// [<c>openapiEnabled</c>] Indicates API order availability.
    /// </summary>
    [JsonPropertyName("openapiEnabled")]
    public bool OpenApiEnabled { get; init; }

    /// <summary>
    /// [<c>nextStateTime</c>] Gives the scheduled transition time.
    /// </summary>
    [JsonPropertyName("nextStateTime")]
    public DateTime? NextStateTime { get; init; }

    /// <summary>
    /// [<c>nextState</c>] Gives the next trading state.
    /// </summary>
    [JsonPropertyName("nextState")]
    public string? NextState { get; init; }

    /// <summary>
    /// [<c>depthMergePrecision</c>] Specifies depth grouping precision.
    /// </summary>
    [JsonPropertyName("depthMergePrecision")]
    public int DepthMergePrecision { get; init; }

    /// <summary>
    /// [<c>baseCurrency</c>] Identifies the base asset.
    /// </summary>
    [JsonPropertyName("baseCurrency")]
    public required string BaseCurrency { get; init; } = default!;

    /// <summary>
    /// [<c>baseCurrencyPrecision</c>] Gives the base asset precision.
    /// </summary>
    [JsonPropertyName("baseCurrencyPrecision")]
    public int BaseCurrencyPrecision { get; init; }

    /// <summary>
    /// [<c>baseCurrencyId</c>] Identifies the base currency.
    /// </summary>
    [JsonPropertyName("baseCurrencyId")]
    public long BaseCurrencyId { get; init; }

    /// <summary>
    /// [<c>baseCurrencyLogo</c>] Links to the base asset icon.
    /// </summary>
    [JsonPropertyName("baseCurrencyLogo")]
    public string? BaseCurrencyLogo { get; init; }

    /// <summary>
    /// [<c>quoteCurrency</c>] Identifies the quote asset.
    /// </summary>
    [JsonPropertyName("quoteCurrency")]
    public required string QuoteCurrency { get; init; } = default!;

    /// <summary>
    /// [<c>quoteCurrencyPrecision</c>] Gives the quote asset precision.
    /// </summary>
    [JsonPropertyName("quoteCurrencyPrecision")]
    public int QuoteCurrencyPrecision { get; init; }

    /// <summary>
    /// [<c>quoteCurrencyId</c>] Identifies the quote currency.
    /// </summary>
    [JsonPropertyName("quoteCurrencyId")]
    public long QuoteCurrencyId { get; init; }

    /// <summary>
    /// [<c>pricePrecision</c>] Gives the decimal places in an order price.
    /// </summary>
    [JsonPropertyName("pricePrecision")]
    public required int PricePrecision { get; init; }

    /// <summary>
    /// [<c>quantityPrecision</c>] Gives the decimal places in a base amount.
    /// </summary>
    [JsonPropertyName("quantityPrecision")]
    public required int QuantityPrecision { get; init; }

    /// <summary>
    /// [<c>orderTypes</c>] Lists supported order types.
    /// </summary>
    [JsonPropertyName("orderTypes")]
    public string[] OrderTypes { get; init; } = default!;

    /// <summary>
    /// [<c>timeInForces</c>] Lists time in force policies.
    /// </summary>
    [JsonPropertyName("timeInForces")]
    public string[] TimeInForces { get; init; } = default!;

    /// <summary>
    /// [<c>displayWeight</c>] Determines display order.
    /// </summary>
    [JsonPropertyName("displayWeight")]
    public int DisplayWeight { get; init; }

    /// <summary>
    /// [<c>displayLevel</c>] Controls visibility.
    /// </summary>
    [JsonPropertyName("displayLevel")]
    public string DisplayLevel { get; init; } = default!;

    /// <summary>
    /// [<c>plates</c>] Lists market segment identifiers.
    /// </summary>
    [JsonPropertyName("plates")]
    public long[] Plates { get; init; } = default!;

    /// <summary>
    /// [<c>filters</c>] Contains any additional trading filters.
    /// </summary>
    [JsonPropertyName("filters")]
    public JsonElement[] Filters { get; init; } = default!;

    /// <summary>
    /// [<c>takerFeeRate</c>] Gives the taker rate.
    /// </summary>
    [JsonPropertyName("takerFeeRate")]
    public decimal? TakerFeeRate { get; init; }

    /// <summary>
    /// [<c>makerFeeRate</c>] Gives the maker rate.
    /// </summary>
    [JsonPropertyName("makerFeeRate")]
    public decimal? MakerFeeRate { get; init; }

    /// <summary>
    /// [<c>chainRelation</c>] Lists network contracts.
    /// </summary>
    [JsonPropertyName("chainRelation")]
    public BitbaseChain[] Chains { get; init; } = default!;

    /// <summary>
    /// [<c>labelList</c>] Lists category labels.
    /// </summary>
    [JsonPropertyName("labelList")]
    public JsonElement[] Labels { get; init; } = default!;

    /// <summary>
    /// [<c>name</c>] Names the base asset.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }
}
