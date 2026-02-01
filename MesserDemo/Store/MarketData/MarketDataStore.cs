using Fluxor;
using MesserDemo.Services;

namespace MesserDemo.Store.MarketData;

// Actions
public class FetchMarketDataAction
{
}

public class FetchMarketDataSuccessAction
{
    public MarketSummary MarketSummary { get; set; }
}

public class FetchMarketDataFailureAction
{
    public string ErrorMessage { get; set; }
}

public class RefreshStockQuoteAction
{
    public string Symbol { get; set; }
}

public class UpdateStockQuoteAction
{
    public StockQuote StockQuote { get; set; }
}

// State
[FeatureState]
public record MarketDataState
{
    private MarketDataState()
    {
    }

    public MarketSummary MarketSummary { get; init; } = new();
    public bool IsLoading { get; init; }
    public string ErrorMessage { get; init; }
    public DateTime LastRefreshed { get; init; }
}

// Reducers
public static class MarketDataReducers
{
    [ReducerMethod]
    public static MarketDataState ReduceFetchMarketDataAction(MarketDataState state, FetchMarketDataAction action)
    {
        return state with
        {
            IsLoading = true,
            ErrorMessage = null
        };
    }

    [ReducerMethod]
    public static MarketDataState ReduceFetchMarketDataSuccessAction(MarketDataState state, FetchMarketDataSuccessAction action)
    {
        return state with
        {
            IsLoading = false,
            MarketSummary = action.MarketSummary,
            LastRefreshed = DateTime.UtcNow,
            ErrorMessage = null
        };
    }

    [ReducerMethod]
    public static MarketDataState ReduceFetchMarketDataFailureAction(MarketDataState state, FetchMarketDataFailureAction action)
    {
        return state with
        {
            IsLoading = false,
            ErrorMessage = action.ErrorMessage
        };
    }

    [ReducerMethod]
    public static MarketDataState ReduceUpdateStockQuoteAction(MarketDataState state, UpdateStockQuoteAction action)
    {
        var updatedStocks = new List<StockQuote>(state.MarketSummary.Stocks);
        var index = updatedStocks.FindIndex(s => s.Symbol == action.StockQuote.Symbol);
        
        if (index >= 0)
        {
            updatedStocks[index] = action.StockQuote;
        }

        var updatedSummary = state.MarketSummary with
        {
            Stocks = updatedStocks,
            LastUpdated = DateTime.UtcNow
        };

        return state with
        {
            MarketSummary = updatedSummary
        };
    }
}

// Effects
public class MarketDataEffects
{
    private readonly IMarketDataService _marketDataService;

    public MarketDataEffects(IMarketDataService marketDataService)
    {
        _marketDataService = marketDataService;
    }

    [EffectMethod]
    public async Task HandleFetchMarketDataAction(FetchMarketDataAction action, IDispatcher dispatcher)
    {
        try
        {
            var marketData = await _marketDataService.GetMarketDataAsync();
            dispatcher.Dispatch(new FetchMarketDataSuccessAction { MarketSummary = marketData });
        }
        catch (Exception ex)
        {
            dispatcher.Dispatch(new FetchMarketDataFailureAction { ErrorMessage = ex.Message });
        }
    }

    [EffectMethod]
    public async Task HandleRefreshStockQuoteAction(RefreshStockQuoteAction action, IDispatcher dispatcher)
    {
        try
        {
            var quote = await _marketDataService.GetStockQuoteAsync(action.Symbol);
            dispatcher.Dispatch(new UpdateStockQuoteAction { StockQuote = quote });
        }
        catch (Exception ex)
        {
            dispatcher.Dispatch(new FetchMarketDataFailureAction { ErrorMessage = ex.Message });
        }
    }
}
