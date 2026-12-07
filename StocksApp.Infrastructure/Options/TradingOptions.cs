namespace StocksApp.Options
{
    public class TradingOptions
    {
        public string Top25PopularStocks { get; set; } = null!;
        public uint DefaultOrderQuantity { get; set; }
    }
}
