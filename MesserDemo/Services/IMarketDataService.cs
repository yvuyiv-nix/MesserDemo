namespace MesserDemo.Services;

public interface IMarketDataService
{
    Task<MarketSummary> GetMarketDataAsync();
    Task<StockQuote> GetStockQuoteAsync(string symbol);
}

public class FakeMarketDataService : IMarketDataService
{
    private static readonly Random Random = new();

    public async Task<MarketSummary> GetMarketDataAsync()
    {
        // Simulate API delay
        await Task.Delay(Random.Next(500, 1500));

        var stocks = new List<StockQuote>
        {
            GenerateStockQuote("AAPL", "Apple Inc."),
            GenerateStockQuote("MSFT", "Microsoft Corporation"),
            GenerateStockQuote("GOOGL", "Alphabet Inc."),
            GenerateStockQuote("AMZN", "Amazon.com Inc."),
            GenerateStockQuote("TSLA", "Tesla Inc."),
            GenerateStockQuote("NVDA", "NVIDIA Corporation")
        };

        var indices = new List<MarketIndex>
        {
            new MarketIndex { Name = "S&P 500", Value = 4700.58m, Change = 25.42m, ChangePercent = 0.55m },
            new MarketIndex { Name = "NASDAQ", Value = 14850.25m, Change = -15.30m, ChangePercent = -0.10m },
            new MarketIndex { Name = "DOW", Value = 37210.81m, Change = 85.15m, ChangePercent = 0.23m }
        };

        return new MarketSummary
        {
            Stocks = stocks,
            Indices = indices,
            LastUpdated = DateTime.UtcNow
        };
    }

    public async Task<StockQuote> GetStockQuoteAsync(string symbol)
    {
        await Task.Delay(Random.Next(300, 800));
        return GenerateStockQuote(symbol, $"{symbol} Company");
    }

    private static StockQuote GenerateStockQuote(string symbol, string name)
    {
        var basePrice = symbol switch
        {
            "AAPL" => 178.50m,
            "MSFT" => 370.20m,
            "GOOGL" => 139.80m,
            "AMZN" => 175.40m,
            "TSLA" => 245.30m,
            "NVDA" => 875.20m,
            _ => 100m
        };

        var changePercent = (decimal)(Random.NextDouble() * 4 - 2); // -2% to +2%
        var change = basePrice * changePercent / 100;

        return new StockQuote
        {
            Symbol = symbol,
            Name = name,
            Price = basePrice + change,
            Change = change,
            ChangePercent = changePercent,
            Volume = (long)(Random.NextInt64(1000000, 50000000)),
            LastUpdated = DateTime.UtcNow
        };
    }
}
