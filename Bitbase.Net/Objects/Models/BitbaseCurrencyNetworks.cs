using System.Text.Json.Serialization;

namespace Bitbase.Net.Objects.Models;

/// <summary>
/// Describes the available transfer routes for one currency.
/// </summary>
public sealed class BitbaseCurrencyNetworks
{
    /// <summary>
    /// [<c>currencyId</c>] Identifies the currency in the catalog.
    /// </summary>
    [JsonPropertyName("currencyId")]
    public required long CurrencyId { get; init; }

    /// <summary>
    /// [<c>currency</c>] Identifies the asset.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>
    /// [<c>withdrawMinAmount</c>] Gives the currency-wide minimum withdrawal.
    /// </summary>
    [JsonPropertyName("withdrawMinAmount")]
    public decimal? MinimumWithdrawal { get; init; }

    /// <summary>
    /// [<c>list</c>] Lists the native transfer routes.
    /// </summary>
    [JsonPropertyName("list")]
    public required BitbaseNetwork[] Networks { get; init; }
}
