using CryptoExchange.Net.Objects.Options;

namespace Bitbase.Net.Objects.Options;

/// <summary>
/// Configures the Bitbase REST and WebSocket clients together.
/// </summary>
public sealed class BitbaseOptions : LibraryOptions<BitbaseRestOptions, BitbaseSocketOptions, BitbaseCredentials, BitbaseEnvironment>
{
    /// <summary>
    /// Resolves shared options while preserving transport-specific settings.
    /// </summary>
    public static BitbaseOptions Create(Action<BitbaseOptions>? configure = null)
    {
        var options = new BitbaseOptions();
        options.Rest.Environment = null!;
        options.Socket.Environment = null!;
        configure?.Invoke(options);
        options.Rest.Environment ??= options.Environment ?? BitbaseEnvironment.Live;
        options.Socket.Environment ??= options.Environment ?? BitbaseEnvironment.Live;
        options.Rest.ApiCredentials ??= options.ApiCredentials;
        options.Socket.ApiCredentials ??= options.ApiCredentials;
        return options;
    }
}
