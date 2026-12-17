using Bitbase.Net.Clients;
using Bitbase.Net.Interfaces.Clients;
using Bitbase.Net.Objects.Options;
using CryptoExchange.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Registers Bitbase clients and the shared HTTP handler.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Configures public REST and socket clients for Bitbase.
    /// </summary>
    public static IServiceCollection AddBitbase(this IServiceCollection services, Action<BitbaseOptions>? configure = null)
    {
        var options = BitbaseOptions.Create(configure);
        services.AddSingleton(Options.Options.Create(options));
        services.AddSingleton(Options.Options.Create(options.Rest));
        services.AddSingleton(Options.Options.Create(options.Socket));
        services.AddHttpClient<IBitbaseRestClient, BitbaseRestClient>((http, provider) =>
        {
            http.Timeout = options.Rest.RequestTimeout;
            return new BitbaseRestClient(http, provider.GetService<ILoggerFactory>(), provider.GetRequiredService<IOptions<BitbaseRestOptions>>());
        }).ConfigurePrimaryHttpMessageHandler(() => LibraryHelpers.CreateHttpClientMessageHandler(options.Rest))
            .SetHandlerLifetime(Timeout.InfiniteTimeSpan);
        services.Add(new ServiceDescriptor(typeof(IBitbaseSocketClient),
            provider => new BitbaseSocketClient(provider.GetRequiredService<IOptions<BitbaseSocketOptions>>(), provider.GetService<ILoggerFactory>()),
            options.SocketClientLifeTime ?? ServiceLifetime.Singleton));
        services.AddSingleton<IBitbaseUserClientProvider>(provider => new BitbaseUserClientProvider(
            provider.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(IBitbaseRestClient)),
            provider.GetRequiredService<ILoggerFactory>(),
            provider.GetRequiredService<IOptions<BitbaseRestOptions>>(),
            provider.GetRequiredService<IOptions<BitbaseSocketOptions>>()));
        return services;
    }
}
