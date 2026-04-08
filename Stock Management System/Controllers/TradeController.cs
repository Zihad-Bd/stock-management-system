using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ServiceContracts;
using ServiceContracts.DTO;
using Services;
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
        private readonly IStocksService _stocksService;
        public TradeController(IFinnhubService myService, IOptions<TradingOptions> tradingOptions, IConfiguration configuration, IStocksService stocksService)
        {
            _finnhubService = myService;
            _tradingOptions = tradingOptions;
            _configuration = configuration;
            _stocksService = stocksService;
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
                Quantity = _tradingOptions.Value.DefaultOrderQuantity
            };
            ViewBag.FinnhubToken = _configuration["FinnhubToken"];
            return View(stockTrade);
        }

        [HttpPost]
        [Route("[controller]/[action]")]
        public async Task<IActionResult> BuyOrder(BuyOrderRequest buyOrderRequest)
        {
            buyOrderRequest.DateAndTimeOfOrder = DateTime.Now;
            ModelState.Clear();
            TryValidateModel(buyOrderRequest);

            if (!ModelState.IsValid)
            {
                ViewBag.Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                StockTrade stockTrade = new StockTrade() { StockName = buyOrderRequest.StockName, Quantity = buyOrderRequest.Quantity, StockSymbol = buyOrderRequest.StockSymbol };
                return View("Index", stockTrade);
            }
            BuyOrderResponse buyOrderResponse = await _stocksService.CreateBuyOrder(buyOrderRequest);
            return RedirectToAction(nameof(Orders));
        }
        [HttpPost]
        [Route("[controller]/[action]")]
        public async Task<IActionResult> SellOrder(SellOrderRequest sellOrderRequest)
        {
            sellOrderRequest.DateAndTimeOfOrder = DateTime.Now;
            ModelState.Clear();
            TryValidateModel(sellOrderRequest);
            if (!ModelState.IsValid)
            {
                ViewBag.Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                StockTrade stockTrade = new StockTrade() { StockName = sellOrderRequest.StockName, Quantity = sellOrderRequest.Quantity, StockSymbol = sellOrderRequest.StockSymbol };
                return View("Index", stockTrade);
            }
            SellOrderResponse sellOrderResponse = await _stocksService.CreateSellOrder(sellOrderRequest);
            return RedirectToAction(nameof(Orders));
        }

        [HttpGet]
        [Route("[controller]/[action]")]
        public async Task<IActionResult> Orders()
        {
            List<BuyOrderResponse> buyOrderResponses = await _stocksService.GetBuyOrders();
            List<SellOrderResponse> sellOrderResponses = await _stocksService.GetSellOrders();
            Orders orders = new Orders() { BuyOrders = buyOrderResponses, SellOrders = sellOrderResponses };
            ViewBag.TradingOptions = _tradingOptions;
            return View(orders);
        }
    }
}
