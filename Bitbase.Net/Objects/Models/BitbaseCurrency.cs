using System.Text.Json.Serialization;

namespace Bitbase.Net.Objects.Models;

/// <summary>
/// Describes a currency in the Bitbase catalog.
/// </summary>
public sealed class BitbaseCurrency
{
    /// <summary>
    /// [<c>id</c>] Identifies the currency.
    /// </summary>
    [JsonPropertyName("id")]
    public long Id { get; init; }

    /// <summary>
    /// [<c>currency</c>] Gives its native code.
    /// </summary>
    [JsonPropertyName("currency")]
    public string Currency { get; init; } = default!;

    /// <summary>
    /// [<c>displayName</c>] Gives its display code.
    /// </summary>
    [JsonPropertyName("displayName")]
    public string DisplayName { get; init; } = default!;

    /// <summary>
    /// [<c>type</c>] Identifies the asset class.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = default!;

    /// <summary>
    /// [<c>nominalValue</c>] Gives the stated value when supplied.
    /// </summary>
    [JsonPropertyName("nominalValue")]
    public decimal? NominalValue { get; init; }

    /// <summary>
    /// [<c>fullName</c>] Gives the currency name.
    /// </summary>
    [JsonPropertyName("fullName")]
    public string? FullName { get; init; }

    /// <summary>
    /// [<c>logo</c>] Links to the icon.
    /// </summary>
    [JsonPropertyName("logo")]
    public string? Logo { get; init; }

    /// <summary>
    /// [<c>cmcLink</c>] Links to CoinMarketCap.
    /// </summary>
    [JsonPropertyName("cmcLink")]
    public string? CmcLink { get; init; }

    /// <summary>
    /// [<c>weight</c>] Determines display order.
    /// </summary>
    [JsonPropertyName("weight")]
    public int Weight { get; init; }

    /// <summary>
    /// [<c>maxPrecision</c>] Specifies the maximum decimal places.
    /// </summary>
    [JsonPropertyName("maxPrecision")]
    public int MaxPrecision { get; init; }

    /// <summary>
    /// [<c>depositStatus</c>] Gives the currency-wide deposit status.
    /// </summary>
    [JsonPropertyName("depositStatus")]
    public int DepositStatus { get; init; }

    /// <summary>
    /// [<c>withdrawStatus</c>] Gives the currency-wide withdrawal status.
    /// </summary>
    [JsonPropertyName("withdrawStatus")]
    public int WithdrawStatus { get; init; }

    /// <summary>
    /// [<c>convertEnabled</c>] Indicates conversion availability.
    /// </summary>
    [JsonPropertyName("convertEnabled")]
    public int ConvertEnabled { get; init; }

    /// <summary>
    /// [<c>transferEnabled</c>] Indicates transfer availability.
    /// </summary>
    [JsonPropertyName("transferEnabled")]
    public int TransferEnabled { get; init; }

    /// <summary>
    /// [<c>isDisplay</c>] Indicates visibility.
    /// </summary>
    [JsonPropertyName("isDisplay")]
    public int IsDisplay { get; init; }

    /// <summary>
    /// [<c>isChainExist</c>] Indicates network availability.
    /// </summary>
    [JsonPropertyName("isChainExist")]
    public int IsChainExist { get; init; }

    /// <summary>
    /// [<c>plates</c>] Lists market segment identifiers.
    /// </summary>
    [JsonPropertyName("plates")]
    public long[] Plates { get; init; } = default!;

    /// <summary>
    /// [<c>isListing</c>] Indicates a spot listing.
    /// </summary>
    [JsonPropertyName("isListing")]
    public int IsListing { get; init; }

    /// <summary>
    /// [<c>withdrawCloseReason</c>] Gives the reason withdrawals are closed.
    /// </summary>
    [JsonPropertyName("withdrawCloseReason")]
    public string? WithdrawCloseReason { get; init; }

    /// <summary>
    /// [<c>chainRelation</c>] Lists network contracts.
    /// </summary>
    [JsonPropertyName("chainRelation")]
    public BitbaseChain[] Chains { get; init; } = default!;
}
