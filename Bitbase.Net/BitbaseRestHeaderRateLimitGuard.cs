using CryptoExchange.Net.Objects;
using CryptoExchange.Net.RateLimiting;
using CryptoExchange.Net.RateLimiting.Interfaces;
using System.Net.Http.Headers;

namespace Bitbase.Net;

/// <summary>
/// Reconciles the public gateway's token balance with requests admitted since the last response.
/// </summary>
internal sealed class BitbaseRestHeaderRateLimitGuard : IRateLimitGuard
{
    private readonly Lock _sync = new();
    private readonly Dictionary<string, (int Capacity, int Remaining, DateTime Expiry)> _balances = new(StringComparer.OrdinalIgnoreCase);

    /// <inheritdoc />
    public string Name => nameof(BitbaseRestHeaderRateLimitGuard);

    /// <inheritdoc />
    public string Description => "Bitbase public gateway token balance";

    private static int? Read(HttpResponseHeaders headers, string name)
        => headers.TryGetValues(name, out var values) && int.TryParse(values.FirstOrDefault(), out var value) ? value : null;

    /// <summary>
    /// Records a server-provided balance for one host. The gateway reports refill tokens per second without an absolute reset time.
    /// </summary>
    internal void Update(RequestDefinition request, HttpResponseHeaders headers)
    {
        var capacity = Read(headers, "x-ratelimit-burst-capacity");
        var remaining = Read(headers, "x-ratelimit-remaining");
        var rate = Read(headers, "x-ratelimit-replenish-rate");
        if (rate is not > 0 || capacity is not > 0 || remaining is not >= 0 || remaining > capacity)
            return;

        // A whole refill interval after receipt is conservative for an unknown server clock boundary.
        var interval = Math.Ceiling((double)capacity.Value / rate.Value);
        lock (_sync)
            _balances[request.BaseAddress] = (capacity.Value, remaining.Value, DateTime.UtcNow.AddSeconds(interval));
    }

    /// <inheritdoc />
    public LimitCheck Check(RateLimitItemType type, RequestDefinition definition, string? apiKey, int requestWeight, string? keySuffix, double allowedRateRatio)
    {
        lock (_sync)
        {
            if (type != RateLimitItemType.Request || !_balances.TryGetValue(definition.BaseAddress, out var state))
                return LimitCheck.NotApplicable;

            var wait = state.Expiry - DateTime.UtcNow;
            var used = state.Capacity - state.Remaining;
            if (wait <= TimeSpan.Zero || used + requestWeight <= state.Capacity * allowedRateRatio)
                return LimitCheck.NotApplicable;

            return LimitCheck.Needed(wait, state.Capacity, TimeSpan.FromSeconds(1), used);
        }
    }

    /// <inheritdoc />
    public RateLimitState ApplyWeight(RateLimitItemType type, RequestDefinition definition, string? apiKey, int requestWeight, string? keySuffix)
    {
        lock (_sync)
        {
            if (type == RateLimitItemType.Request && _balances.TryGetValue(definition.BaseAddress, out var state))
                _balances[definition.BaseAddress] = (state.Capacity, Math.Max(0, state.Remaining - requestWeight), state.Expiry);
        }
        return RateLimitState.NotApplied;
    }

    /// <inheritdoc />
    public void Reset(RateLimitItemType type, RequestDefinition definition, string? apiKey, string? keySuffix, int? amount)
    {
        lock (_sync)
            _balances.Remove(definition.BaseAddress);
    }
}
