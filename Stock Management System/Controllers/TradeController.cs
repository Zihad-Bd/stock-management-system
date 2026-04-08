using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Stock_Management_System.Models;
using Stock_Management_System.ServiceContracts;
using Stock_Management_System.Services;

namespace Stock_Management_System.Controllers
{
    public class TradeController : Controller
    {
        private readonly IFinnhubService _finnhubService;
        private readonly IOptions<TradingOptions> _tradingOptions;
        private readonly IConfiguration _configuration;
        public TradeController(IFinnhubService myService, IOptions<TradingOptions> tradingOptions, IConfiguration configuration)
        {
            _finnhubService = myService;
            _tradingOptions = tradingOptions;
            _configuration = configuration;
        }
        [Route("/")]
        [Route("/trade/index")]
        [Route("/trade")]
        public async Task<IActionResult> Index()
        {
            if (_tradingOptions.Value.DefaultStockSymbol == null)
            {
                _tradingOptions.Value.DefaultStockSymbol = "MSFT";
            }
            Dictionary<string, object>? responseDictionary1 = await _finnhubService.GetStockPriceQuote(_tradingOptions.Value.DefaultStockSymbol);
            Dictionary<string, object>? responseDictionary2 = await _finnhubService.GetCompanyProfile(_tradingOptions.Value.DefaultStockSymbol);
            StockTrade stockTrade = new StockTrade
            {
                StockSymbol = _tradingOptions.Value.DefaultStockSymbol,
                StockName = responseDictionary2["name"].ToString(),
                Price = Convert.ToDouble(responseDictionary1["c"].ToString()),
            };
            ViewBag.FinnhubToken = _configuration["FinnhubToken"];
            return View(stockTrade);
        }
    }
}
