# Bitbase.Net

A .NET 10 client for public spot and linear perpetual market data on [Bitbase](https://www.bitbase.com/). It uses CryptoExchange.Net 13.4.0. All supported methods work without credentials.

## Getting started

Reference `Bitbase.Net/Bitbase.Net.csproj` and use native market names such as `btc_usdt`.

```csharp
using Bitbase.Net.Clients;

using var rest = new BitbaseRestClient();
var ticker = await rest.MarketApi.GetFuturesTickerAsync("btc_usdt");
if (ticker.Success)
    Console.WriteLine(ticker.Data.LastPrice);

using var socket = new BitbaseSocketClient();
var subscription = await socket.SpotApi.SubscribeToTradeUpdatesAsync(
    ["btc_usdt", "eth_usdt"],
    update => Console.WriteLine($"{update.Data.Symbol} {update.Data.Price}"));

if (subscription.Success)
{
    await Task.Delay(TimeSpan.FromSeconds(30));
    await subscription.Data.CloseAsync();
}
```

For dependency injection, call `services.AddBitbase()` and resolve `IBitbaseRestClient` or `IBitbaseSocketClient`.

## Public data sources

| Client | Available data |
| --- | --- |
| `MarketApi` | Currency catalog, transfer networks by currency ID, spot pairs, rolling spot tickers, best spot quotes, perpetual contracts and a perpetual quote by symbol |
| `SpotApi` | All-market tickers, five-level replacement books, individual matches |
| `FuturesApi` | All-market aggregate prices, rolling volumes and individual matches |

The [v2 futures API](https://www.bitbase.com/api-document) documents the [quote snapshot](https://www.bitbase.com/api-document?doc=v2-public-q-agg-ticker), [WebSocket protocol](https://www.bitbase.com/api-document?doc=v2-ws-public), [matches](https://www.bitbase.com/api-document?doc=v2-ws-public-trade), [aggregate ticker](https://www.bitbase.com/api-document?doc=v2-ws-public-agg-ticker) and [24-hour ticker](https://www.bitbase.com/api-document?doc=v2-ws-public-ticker).

The [spot page](https://www.bitbase.com/trade/btc_usdt), [futures page](https://www.bitbase.com/futures/trade/btc_usdt) and [wallet](https://www.bitbase.com/accounts/assets/wallet/deposit) also use public endpoints on `www.bitbase.com`. The spot and wallet endpoints, full contract catalog and plural WebSocket channels are website interfaces and can change independently of the documented API. The client uses `stream.bitbase.com/public` for spot and `fstream.bitbase.com/ws/market?type=SYMBOL` for perpetuals.

* Spot trades report base quantity. A true buyer-is-maker flag denotes an aggressive sell. Depth messages replace both sides and use an update ID.
* Perpetual quantities are contract counts. Multiply them by the contract size for a linear contract's base amount. The aggregate stream repeats contract volume in `v`. Use the separate `tickers` stream for quote turnover.
* Percentage changes are ratios. Multiply by 100 for display. Times use UTC.
* The client limits spot batches to 45 markets, perpetual batches to 16, and connection sharing to 90 topics. These are conservative operational limits based on public stream checks. A text error without a request ID cannot confirm a subscription.
* REST requests share a local limit of 10 requests per second per host. Where available, the gateway's reported remaining tokens further restrict requests. A null result with a success code produces `BitbaseExchange.MissingResult`.

Run `dotnet test Bitbase.Net.slnx` to build the library and execute the in-memory gateway tests.
