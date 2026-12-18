# Bitbase.Net

A .NET 10 client for public linear perpetual market data on [Bitbase](https://www.bitbase.com/). It uses CryptoExchange.Net 13.4.0. All supported methods work without credentials.

## Getting started

Reference `Bitbase.Net/Bitbase.Net.csproj` and use native market names such as `btc_usdt`.

```csharp
using Bitbase.Net.Clients;

using var rest = new BitbaseRestClient();
var ticker = await rest.MarketApi.GetFuturesTickerAsync("btc_usdt");
if (ticker.Success)
    Console.WriteLine(ticker.Data.LastPrice);

using var socket = new BitbaseSocketClient();
var subscription = await socket.FuturesApi.SubscribeToTradeUpdatesAsync(
    ["btc_usdt", "eth_usdt"],
    update => Console.WriteLine($"{update.Data.Symbol} {update.Data.Price}"));

if (subscription.Success)
{
    await Task.Delay(TimeSpan.FromSeconds(30));
    await subscription.Data.CloseAsync();
}
```

For dependency injection, call `services.AddBitbase()` and resolve `IBitbaseRestClient` or `IBitbaseSocketClient`.

## Public futures API

The client uses Bitbase's [v2 public API](https://www.bitbase.com/api-document) and [public WebSocket protocol](https://www.bitbase.com/api-document?doc=v2-ws-public). Spot markets and wallet or transfer networks are outside its scope.

| Method | Data |
| --- | --- |
| `MarketApi.GetFundingRateHistoryAsync` | [Funding records](https://www.bitbase.com/api-document?doc=v2-public-q-funding-rate-record) for one contract or all symbols, up to 200 rows per page |
| `MarketApi.GetFuturesSymbolAsync` | [Contract configuration](https://www.bitbase.com/api-document?doc=v2-public-symbol-detail), including size and quantity increments, for one symbol |
| `MarketApi.GetFuturesTickerAsync` | [Quote snapshot](https://www.bitbase.com/api-document?doc=v2-public-q-agg-ticker) for one symbol |
| `FuturesApi.SubscribeToAggregateUpdatesAsync` | [Aggregate quotes](https://www.bitbase.com/api-document?doc=v2-ws-public-agg-ticker) on `agg_ticker@<symbol>` |
| `FuturesApi.SubscribeToTradeUpdatesAsync` | [Individual trades](https://www.bitbase.com/api-document?doc=v2-ws-public-trade) on `trade@<symbol>` |

* To discover candidates, omit the symbol in funding history. If `HasNext` is true, pass the last record's string `Id` unchanged as `id` to read older records. Deduplicate the symbols and verify them individually. Newly listed contracts can be absent until their first funding record.
* Multiply contract quantities by the contract size to get the linear contract's base amount. Both `a` and `v` in the aggregate stream carry contract volume. Neither represents quote turnover. Times use UTC.
* A subscription accepts up to 16 symbols. The client shares up to 90 topics per connection. Each update refers to one symbol.
* REST clients share a local limit of six requests per second per host. The server's reported remaining tokens can restrict requests further. A null result with a success code produces `BitbaseExchange.MissingResult`.

Run `dotnet test Bitbase.Net.slnx` to build the library and execute the in-memory gateway tests.
