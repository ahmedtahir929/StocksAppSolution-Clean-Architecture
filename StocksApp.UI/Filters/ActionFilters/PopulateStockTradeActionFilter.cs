using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;
using ServiceContracts;
using StocksApp.Options;
using StocksApp.ViewModels;
using System.Text.Json;

namespace StocksApp.Filters.ActionFilters
{
  public class PopulateStockTradeActionFilter : IAsyncActionFilter
  {
    private readonly ILogger<PopulateStockTradeActionFilter> _logger;
    private readonly IFinnhubStockPriceQuoteService _finnhubStockPriceQuoteService;
    private readonly IFinnhubCompanyProfileService _finnhubCompanyProfileService;
    private readonly TradingOptions _tradingOptions;
    private readonly string _defaultStockSymbol = "MSFT";

    public PopulateStockTradeActionFilter(
      ILogger<PopulateStockTradeActionFilter> logger,
      IFinnhubStockPriceQuoteService finnhubStockPriceQuoteService,
      IFinnhubCompanyProfileService finnhubCompanyProfileService,
      IOptions<TradingOptions> tradingOptions)
    {
      _logger = logger;
      _finnhubStockPriceQuoteService = finnhubStockPriceQuoteService;
      _finnhubCompanyProfileService = finnhubCompanyProfileService;
      _tradingOptions = tradingOptions.Value;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
      //TO DO: before logic
      _logger.LogInformation("{ActionFilterName}.{MethodName}() invoked - before logic", nameof(PopulateStockTradeActionFilter), nameof(OnActionExecutionAsync));

      var stockSymbol =
        context.ActionArguments.TryGetValue("stockSymbol", out var value)
        ? value as string ?? _defaultStockSymbol
        : _defaultStockSymbol;

      var companyProfile = 
        await _finnhubCompanyProfileService.GetCompanyProfile(stockSymbol);
      var stockQuote = 
        await _finnhubStockPriceQuoteService.GetStockPriceQuote(stockSymbol);

      StockTrade stockTrade = new StockTrade
      {
        StockSymbol = stockSymbol,
        Quantity = _tradingOptions.DefaultOrderQuantity
      };

      if (companyProfile != null)
      {
        if (companyProfile.TryGetValue("name", out var name))
          stockTrade.StockName = name?.ToString();
        if (companyProfile.TryGetValue("ticker", out var ticker))
          stockTrade.StockSymbol = ticker?.ToString();
        if (companyProfile.TryGetValue("logo", out var logo))
          stockTrade.Logo = logo?.ToString();
      }

      if (stockQuote != null && stockQuote.TryGetValue("c", out var currentPrice))
      {
        if (currentPrice is JsonElement element)
          stockTrade.Price = element.GetDouble();
      }

      context.HttpContext.Items[nameof(StockTrade)] = stockTrade;

      await next();

      //TO DO: after logic
      _logger.LogInformation("{ActionFilterName}.{MethodName}() invoked - after logic", nameof(PopulateStockTradeActionFilter), nameof(OnActionExecutionAsync));
    }
  }
}
