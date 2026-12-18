using System.Net;
using System.Text;
using System.Text.Json;
using Bitbase.Net.Clients;
using Bitbase.Net.Objects.Options;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Testing;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[assembly: DoNotParallelize]

namespace Bitbase.Net.UnitTests;

[TestClass]
public sealed class GatewayTests
{
    [TestMethod]
    public async Task CurrencyCatalog_IdentifiesTheLibraryWithoutChangingSharedHttpClientHeaders_TestAsync()
    {
        using var http = new HttpClient(new Gateway("""{"rc":0,"result":{"currencies":[]}}"""));
        using var client = Client(http, "catalog");

        var response = await client.MarketApi.GetCurrenciesAsync();

        Assert.IsTrue(response.Success, response.Error?.Message);
        Assert.AreEqual($"CryptoExchange.Net/{client.CryptoExchangeLibVersion}", response.RequestHeaders?.UserAgent.ToString(),
            "The public catalog request must identify the running CryptoExchange.Net version.");
        Assert.IsEmpty(http.DefaultRequestHeaders.UserAgent, "Other users of the HTTP client must keep their own headers.");
    }

    [TestMethod]
    public async Task TokenBalance_StopsNextRequestOnSameHostAndLeavesOtherHostsAvailable()
    {
        // Synthetic exhausted balance using the public v2 headers observed on 2026-12-16.
        var handler = new Gateway("""{"returnCode":0,"msgInfo":"success","result":{"s":"btc_usdt","c":"43955.7"}}""", exhausted: true);
        using var http = new HttpClient(handler);
        using var publicClient = Client(http, "public");
        using var otherClient = Client(http, "other");

        var first = await publicClient.MarketApi.GetFuturesTickerAsync("btc_usdt");
        var blocked = await publicClient.MarketApi.GetFuturesTickerAsync("eth_usdt");
        var independent = await otherClient.MarketApi.GetFuturesTickerAsync("eth_usdt");

        Assert.IsTrue(first.Success, first.Error?.Message);
        Assert.IsInstanceOfType<ClientRateLimitError>(blocked.Error);
        Assert.IsTrue(independent.Success, independent.Error?.Message);
        Assert.AreEqual(2, handler.Requests);
    }

    [TestMethod]
    public async Task NetworkDetail_SuccessWithoutResult_DoesNotFabricateARoute()
    {
        // Public currency-v2/7 response observed on 2026-12-17.
        using var http = new HttpClient(new Gateway("""{"rc":0,"mc":"SUCCESS","ma":[],"result":null}"""));
        using var client = Client(http, "wallet");

        var response = await client.MarketApi.GetCurrencyNetworksAsync(7);

        Assert.IsFalse(response.Success);
        Assert.AreEqual(BitbaseExchange.MissingResult, response.Error?.ErrorCode);
    }

    [TestMethod]
    public async Task Subscription_NegativeAcknowledgement_FailsTheEntireBatch()
    {
        // Synthetic rejection using the spot gateway's correlated acknowledgement shape.
        var environment = EnvironmentFor("spot");
        using var client = new BitbaseSocketClient(options => options.Environment = environment);
        var socket = TestHelpers.ConfigureSocketClient(client, environment.SpotAddress);
        socket.OnMessageSend += text =>
        {
            using var request = JsonDocument.Parse(text);
            var id = request.RootElement.GetProperty("id");
            socket.InvokeMessage(JsonSerializer.Serialize(new { id, code = 400, msg = "Invalid parameter", method = "SUBSCRIBE" }));
        };

        var response = await client.SpotApi.SubscribeToTradeUpdatesAsync(["btc_usdt", "eth_usdt"], _ => { });

        Assert.IsFalse(response.Success);
        Assert.AreEqual(400, response.Error?.Code);
    }

    private static BitbaseEnvironment EnvironmentFor(string host)
        => new("Replay", $"https://{host}.invalid", "wss://spot.invalid", "wss://futures.invalid");

    private static BitbaseRestClient Client(HttpClient http, string host)
        => new(http, null, Options.Create(new BitbaseRestOptions
        {
            Environment = EnvironmentFor(host),
            RateLimitingBehaviour = RateLimitingBehaviour.Fail
        }));

    private sealed class Gateway(string body, bool exhausted = false) : HttpMessageHandler
    {
        public int Requests { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests++;
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                RequestMessage = request,
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            };
            if (exhausted)
            {
                response.Headers.Add("x-ratelimit-remaining", "0");
                response.Headers.Add("x-ratelimit-burst-capacity", "20");
                response.Headers.Add("x-ratelimit-replenish-rate", "20");
            }
            return Task.FromResult(response);
        }
    }
}
