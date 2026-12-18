using Bitbase.Net.Converters;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.RateLimiting;
using CryptoExchange.Net.RateLimiting.Guards;
using CryptoExchange.Net.RateLimiting.Interfaces;
using System.Text.Json;

namespace Bitbase.Net;

/// <summary>
/// Provides the public Bitbase market conventions and request budget.
/// </summary>
public static class BitbaseExchange
{
    /// <summary>
    /// Identifies Bitbase in client events.
    /// </summary>
    public const string ExchangeName = "Bitbase";

    /// <summary>
    /// Identifies a successful response for which the venue returned a null result.
    /// </summary>
    public const string MissingResult = "missing_result";

    /// <summary>
    /// Limits a spot request to a tested batch of symbols.
    /// </summary>
    public const int SpotBatchSize = 45;

    /// <summary>
    /// Keeps futures subscription messages short, including for long market names.
    /// </summary>
    public const int FuturesBatchSize = 16;

    /// <summary>
    /// Tracks the public gateway token bucket across client instances.
    /// </summary>
    internal static BitbaseRestHeaderRateLimitGuard HeaderLimit { get; } = new();

    /// <summary>
    /// Shares a conservative public request budget across clients for the same host.
    /// </summary>
    public static IRateLimitGate RateLimiter { get; } = new RateLimitGate(ExchangeName)
        .AddGuard(HeaderLimit)
        .AddGuard(new RateLimitGuard(RateLimitGuard.PerHost, [], 10, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));

    /// <summary>
    /// Uses CryptoExchange.Net's numeric string and Unix timestamp converters.
    /// </summary>
    internal static JsonSerializerOptions SerializerOptions { get; } =
        CryptoExchange.Net.Converters.SystemTextJson.SerializerOptions.WithConverters(JsonSerializerContextCache.GetOrCreate<BitbaseJsonContext>());

    /// <summary>
    /// Identifies the running CryptoExchange.Net version on REST requests and WebSocket handshakes.
    /// </summary>
    internal static string GetUserAgent(BaseClient baseClient)
        => "CryptoExchange.Net/" + baseClient.CryptoExchangeLibVersion;

    /// <summary>
    /// Formats a spot or perpetual market identifier.
    /// </summary>
    public static string FormatSymbol(string baseAsset, string quoteAsset)
        => baseAsset.ToLowerInvariant() + "_" + quoteAsset.ToLowerInvariant();
}
