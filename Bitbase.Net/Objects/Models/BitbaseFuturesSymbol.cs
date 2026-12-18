using System.Text.Json;
using System.Text.Json.Serialization;

namespace Bitbase.Net.Objects.Models;

/// <summary>
/// Describes the configuration returned by the public futures symbol detail endpoint.
/// </summary>
public sealed class BitbaseFuturesSymbol
{
    /// <summary>
    /// [<c>id</c>] Identifies the contract.
    /// </summary>
    [JsonPropertyName("id")]
    public long Id { get; init; }

    /// <summary>
    /// [<c>symbol</c>] Names the contract.
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string Symbol { get; init; } = default!;

    /// <summary>
    /// [<c>symbolGroupId</c>] Identifies the symbol group.
    /// </summary>
    [JsonPropertyName("symbolGroupId")]
    public long SymbolGroupId { get; init; }

    /// <summary>
    /// [<c>pair</c>] Identifies the underlying market.
    /// </summary>
    [JsonPropertyName("pair")]
    public string Pair { get; init; } = default!;

    /// <summary>
    /// [<c>contractType</c>] Distinguishes perpetual and delivery contracts.
    /// </summary>
    [JsonPropertyName("contractType")]
    public required string ContractType { get; init; } = default!;

    /// <summary>
    /// [<c>productType</c>] Identifies the product category.
    /// </summary>
    [JsonPropertyName("productType")]
    public required string ProductType { get; init; } = default!;

    /// <summary>
    /// [<c>predictEventType</c>] Names the prediction event type.
    /// </summary>
    [JsonPropertyName("predictEventType")]
    public string? PredictEventType { get; init; }

    /// <summary>
    /// [<c>predictEventParam</c>] Gives optional prediction parameters.
    /// </summary>
    [JsonPropertyName("predictEventParam")]
    public JsonElement? PredictEventParam { get; init; }

    /// <summary>
    /// [<c>predictEventSort</c>] Specifies event ordering.
    /// </summary>
    [JsonPropertyName("predictEventSort")]
    public int? PredictEventSort { get; init; }

    /// <summary>
    /// [<c>underlyingType</c>] Identifies the margin convention.
    /// </summary>
    [JsonPropertyName("underlyingType")]
    public required string UnderlyingType { get; init; } = default!;

    /// <summary>
    /// [<c>contractSize</c>] Gives the multiplier per contract.
    /// </summary>
    [JsonPropertyName("contractSize")]
    public required decimal ContractSize { get; init; }

    /// <summary>
    /// [<c>tradeSwitch</c>] Indicates whether trading is enabled.
    /// </summary>
    [JsonPropertyName("tradeSwitch")]
    public required bool TradeSwitch { get; init; }

    /// <summary>
    /// [<c>openSwitch</c>] Indicates whether new positions may open.
    /// </summary>
    [JsonPropertyName("openSwitch")]
    public required bool OpenSwitch { get; init; }

    /// <summary>
    /// [<c>isDisplay</c>] Indicates visibility.
    /// </summary>
    [JsonPropertyName("isDisplay")]
    public required bool IsDisplay { get; init; }

    /// <summary>
    /// [<c>isOpenApi</c>] Indicates API order availability.
    /// </summary>
    [JsonPropertyName("isOpenApi")]
    public required bool IsOpenApi { get; init; }

    /// <summary>
    /// [<c>state</c>] Gives the market status code.
    /// </summary>
    [JsonPropertyName("state")]
    public required int State { get; init; }

    /// <summary>
    /// [<c>initLeverage</c>] Gives the initial leverage, not the maximum.
    /// </summary>
    [JsonPropertyName("initLeverage")]
    public decimal InitLeverage { get; init; }

    /// <summary>
    /// [<c>initPositionType</c>] Gives the initial margin mode.
    /// </summary>
    [JsonPropertyName("initPositionType")]
    public string InitPositionType { get; init; } = default!;

    /// <summary>
    /// [<c>baseCoin</c>] Identifies the underlying asset.
    /// </summary>
    [JsonPropertyName("baseCoin")]
    public required string BaseCoin { get; init; } = default!;

    /// <summary>
    /// [<c>spotCoin</c>] Gives the corresponding spot ticker.
    /// </summary>
    [JsonPropertyName("spotCoin")]
    public string? SpotCoin { get; init; }

    /// <summary>
    /// [<c>quoteCoin</c>] Identifies the quote asset.
    /// </summary>
    [JsonPropertyName("quoteCoin")]
    public required string QuoteCoin { get; init; } = default!;

    /// <summary>
    /// [<c>baseCoinPrecision</c>] Gives the underlying precision.
    /// </summary>
    [JsonPropertyName("baseCoinPrecision")]
    public int BaseCoinPrecision { get; init; }

    /// <summary>
    /// [<c>baseCoinDisplayPrecision</c>] Gives the displayed underlying precision.
    /// </summary>
    [JsonPropertyName("baseCoinDisplayPrecision")]
    public int BaseCoinDisplayPrecision { get; init; }

    /// <summary>
    /// [<c>quoteCoinPrecision</c>] Gives the quote precision.
    /// </summary>
    [JsonPropertyName("quoteCoinPrecision")]
    public int QuoteCoinPrecision { get; init; }

    /// <summary>
    /// [<c>quoteCoinDisplayPrecision</c>] Gives the displayed quote precision.
    /// </summary>
    [JsonPropertyName("quoteCoinDisplayPrecision")]
    public int QuoteCoinDisplayPrecision { get; init; }

    /// <summary>
    /// [<c>quantityPrecision</c>] Specifies decimal places for contracts.
    /// </summary>
    [JsonPropertyName("quantityPrecision")]
    public required int QuantityPrecision { get; init; }

    /// <summary>
    /// [<c>pricePrecision</c>] Specifies decimal places for price.
    /// </summary>
    [JsonPropertyName("pricePrecision")]
    public required int PricePrecision { get; init; }

    /// <summary>
    /// [<c>supportOrderType</c>] Lists order types.
    /// </summary>
    [JsonPropertyName("supportOrderType")]
    public string SupportOrderType { get; init; } = default!;

    /// <summary>
    /// [<c>supportTimeInForce</c>] Lists time in force policies.
    /// </summary>
    [JsonPropertyName("supportTimeInForce")]
    public string SupportTimeInForce { get; init; } = default!;

    /// <summary>
    /// [<c>supportEntrustType</c>] Lists conditional order types.
    /// </summary>
    [JsonPropertyName("supportEntrustType")]
    public string SupportEntrustType { get; init; } = default!;

    /// <summary>
    /// [<c>supportPositionType</c>] Lists margin modes.
    /// </summary>
    [JsonPropertyName("supportPositionType")]
    public string SupportPositionType { get; init; } = default!;

    /// <summary>
    /// [<c>minQty</c>] Gives the minimum order size in contracts.
    /// </summary>
    [JsonPropertyName("minQty")]
    public required decimal MinimumQuantity { get; init; }

    /// <summary>
    /// [<c>minNotional</c>] Gives the minimum order value.
    /// </summary>
    [JsonPropertyName("minNotional")]
    public decimal? MinNotional { get; init; }

    /// <summary>
    /// [<c>maxNotional</c>] Gives the maximum order value.
    /// </summary>
    [JsonPropertyName("maxNotional")]
    public decimal? MaxNotional { get; init; }

    /// <summary>
    /// [<c>multiplierDown</c>] Gives the lower price bound ratio.
    /// </summary>
    [JsonPropertyName("multiplierDown")]
    public decimal? MultiplierDown { get; init; }

    /// <summary>
    /// [<c>multiplierUp</c>] Gives the upper price bound ratio.
    /// </summary>
    [JsonPropertyName("multiplierUp")]
    public decimal? MultiplierUp { get; init; }

    /// <summary>
    /// [<c>maxOpenOrders</c>] Limits regular open orders.
    /// </summary>
    [JsonPropertyName("maxOpenOrders")]
    public int MaxOpenOrders { get; init; }

    /// <summary>
    /// [<c>maxEntrusts</c>] Limits conditional orders.
    /// </summary>
    [JsonPropertyName("maxEntrusts")]
    public int MaxEntrusts { get; init; }

    /// <summary>
    /// [<c>makerFee</c>] Gives the maker rate.
    /// </summary>
    [JsonPropertyName("makerFee")]
    public decimal? MakerFee { get; init; }

    /// <summary>
    /// [<c>takerFee</c>] Gives the taker rate.
    /// </summary>
    [JsonPropertyName("takerFee")]
    public decimal? TakerFee { get; init; }

    /// <summary>
    /// [<c>liquidationFee</c>] Gives the liquidation rate.
    /// </summary>
    [JsonPropertyName("liquidationFee")]
    public decimal? LiquidationFee { get; init; }

    /// <summary>
    /// [<c>marketTakeBound</c>] Limits market price deviations.
    /// </summary>
    [JsonPropertyName("marketTakeBound")]
    public decimal? MarketTakeBound { get; init; }

    /// <summary>
    /// [<c>depthPrecisionMerge</c>] Specifies depth grouping precision.
    /// </summary>
    [JsonPropertyName("depthPrecisionMerge")]
    public int DepthPrecisionMerge { get; init; }

    /// <summary>
    /// [<c>labels</c>] Lists contract labels.
    /// </summary>
    [JsonPropertyName("labels")]
    public JsonElement[] Labels { get; init; } = default!;

    /// <summary>
    /// [<c>onboardDate</c>] Gives the listing time.
    /// </summary>
    [JsonPropertyName("onboardDate")]
    public DateTime? OnboardDate { get; init; }

    /// <summary>
    /// [<c>enName</c>] Gives the English name.
    /// </summary>
    [JsonPropertyName("enName")]
    public string? EnName { get; init; }

    /// <summary>
    /// [<c>cnName</c>] Gives the Chinese name.
    /// </summary>
    [JsonPropertyName("cnName")]
    public string? CnName { get; init; }

    /// <summary>
    /// [<c>minStepPrice</c>] Gives the minimum price increment.
    /// </summary>
    [JsonPropertyName("minStepPrice")]
    public required decimal MinStepPrice { get; init; }

    /// <summary>
    /// [<c>minPrice</c>] Gives the price floor.
    /// </summary>
    [JsonPropertyName("minPrice")]
    public decimal? MinPrice { get; init; }

    /// <summary>
    /// [<c>maxPrice</c>] Gives the price ceiling.
    /// </summary>
    [JsonPropertyName("maxPrice")]
    public decimal? MaxPrice { get; init; }

    /// <summary>
    /// [<c>deliveryDate</c>] Gives the raw delivery time field.
    /// </summary>
    [JsonPropertyName("deliveryDate")]
    public DateTime? DeliveryDate { get; init; }

    /// <summary>
    /// [<c>deliveryPrice</c>] Gives the delivery price when applicable.
    /// </summary>
    [JsonPropertyName("deliveryPrice")]
    public decimal? DeliveryPrice { get; init; }

    /// <summary>
    /// [<c>deliveryCompletion</c>] Indicates delivery completion.
    /// </summary>
    [JsonPropertyName("deliveryCompletion")]
    public bool DeliveryCompletion { get; init; }

    /// <summary>
    /// [<c>cnDesc</c>] Gives the Chinese description.
    /// </summary>
    [JsonPropertyName("cnDesc")]
    public string? CnDesc { get; init; }

    /// <summary>
    /// [<c>enDesc</c>] Gives the English description.
    /// </summary>
    [JsonPropertyName("enDesc")]
    public string? EnDesc { get; init; }

    /// <summary>
    /// [<c>cnRemark</c>] Gives the Chinese remark.
    /// </summary>
    [JsonPropertyName("cnRemark")]
    public string? CnRemark { get; init; }

    /// <summary>
    /// [<c>enRemark</c>] Gives the English remark.
    /// </summary>
    [JsonPropertyName("enRemark")]
    public string? EnRemark { get; init; }

    /// <summary>
    /// [<c>plates</c>] Lists market segment identifiers.
    /// </summary>
    [JsonPropertyName("plates")]
    public long[] Plates { get; init; } = default!;

    /// <summary>
    /// [<c>fastTrackCallbackRate1</c>] Gives the first trailing preset.
    /// </summary>
    [JsonPropertyName("fastTrackCallbackRate1")]
    public decimal? FastTrackCallbackRate1 { get; init; }

    /// <summary>
    /// [<c>fastTrackCallbackRate2</c>] Gives the second trailing preset.
    /// </summary>
    [JsonPropertyName("fastTrackCallbackRate2")]
    public decimal? FastTrackCallbackRate2 { get; init; }

    /// <summary>
    /// [<c>minTrackCallbackRate</c>] Gives the lowest trailing rate.
    /// </summary>
    [JsonPropertyName("minTrackCallbackRate")]
    public decimal? MinTrackCallbackRate { get; init; }

    /// <summary>
    /// [<c>maxTrackCallbackRate</c>] Gives the highest trailing rate.
    /// </summary>
    [JsonPropertyName("maxTrackCallbackRate")]
    public decimal? MaxTrackCallbackRate { get; init; }

    /// <summary>
    /// [<c>latestPriceDeviation</c>] Limits the deviation from the mark price.
    /// </summary>
    [JsonPropertyName("latestPriceDeviation")]
    public decimal? LatestPriceDeviation { get; init; }

    /// <summary>
    /// [<c>marketOpenTakeBound</c>] Limits opening deviations.
    /// </summary>
    [JsonPropertyName("marketOpenTakeBound")]
    public decimal? MarketOpenTakeBound { get; init; }

    /// <summary>
    /// [<c>marketCloseTakeBound</c>] Limits closing deviations.
    /// </summary>
    [JsonPropertyName("marketCloseTakeBound")]
    public decimal? MarketCloseTakeBound { get; init; }

    /// <summary>
    /// [<c>offTime</c>] Gives the scheduled close time.
    /// </summary>
    [JsonPropertyName("offTime")]
    public DateTime? OffTime { get; init; }

    /// <summary>
    /// [<c>labelList</c>] Lists display labels.
    /// </summary>
    [JsonPropertyName("labelList")]
    public JsonElement[] LabelList { get; init; } = default!;

    /// <summary>
    /// [<c>name</c>] Names the underlying asset.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }
}
