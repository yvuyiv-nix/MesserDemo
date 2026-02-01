namespace MesserDemo.Services;

public record StockQuote
{
    public string Symbol { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public decimal Change { get; set; }
    public decimal ChangePercent { get; set; }
    public long Volume { get; set; }
    public DateTime LastUpdated { get; set; }
}

public record MarketIndex
{
    public string Name { get; set; }
    public decimal Value { get; set; }
    public decimal Change { get; set; }
    public decimal ChangePercent { get; set; }
}

public record MarketSummary
{
    public List<StockQuote> Stocks { get; set; } = new();
    public List<MarketIndex> Indices { get; set; } = new();
    public DateTime LastUpdated { get; set; }
}
