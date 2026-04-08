using Entities;
using ServiceContracts;
using ServiceContracts.DTO;
using Services.Helpers;

namespace Services
{
    public class StocksService : IStocksService
    {
        private readonly List<BuyOrder> _buyOrders;
        private readonly List<SellOrder> _sellOrders;

        public StocksService()
        {
            _buyOrders = new List<BuyOrder>();
            _sellOrders = new List<SellOrder>();
        }

        public async Task<BuyOrderResponse> CreateBuyOrder(BuyOrderRequest? buyOrderRequest)
        {
            if (buyOrderRequest == null)
            {
                throw new ArgumentNullException(nameof(buyOrderRequest));
            }
            #region manual validation
            // manual validation
            //if (buyOrderRequest.Quantity is < 1 or > 100000)
            //{
            //    throw new ArgumentException(nameof(buyOrderRequest.Quantity));
            //}
            //if (buyOrderRequest.Price is < 1 or > 10000)
            //{
            //    throw new ArgumentException(nameof(buyOrderRequest.Price));
            //}
            //if (string.IsNullOrEmpty(buyOrderRequest.StockSymbol))
            //{
            //    throw new ArgumentException(nameof(buyOrderRequest.StockSymbol));
            //}
            //if (buyOrderRequest.DateAndTimeOfOrder < DateTime.Parse("2000-01-01"))
            //{
            //    throw new ArgumentException(nameof(buyOrderRequest.DateAndTimeOfOrder));
            //}
            #endregion
            //model validation
            ValidationHelper.ModelValidation(buyOrderRequest);
            BuyOrder buyOrder = buyOrderRequest.ToBuyOrder();
            buyOrder.BuyOrderID = Guid.NewGuid();
            _buyOrders.Add(buyOrder);
            BuyOrderResponse buyOrderResponse = buyOrder.ToBuyOrderResponse();
            return buyOrderResponse;
        }

        public async Task<SellOrderResponse> CreateSellOrder(SellOrderRequest? sellOrderRequest)
        {
            if (sellOrderRequest == null)
            {
                throw new ArgumentNullException(nameof(sellOrderRequest));
            }
            //model validation
            ValidationHelper.ModelValidation(sellOrderRequest);
            SellOrder sellOrder = sellOrderRequest.ToSellOrder();
            sellOrder.SellOrderID = Guid.NewGuid();
            _sellOrders.Add(sellOrder);
            SellOrderResponse sellOrderResponse = sellOrder.ToSellOrderResponse();
            return sellOrderResponse;
        }

        public async Task<List<BuyOrderResponse>> GetBuyOrders()
        {
            return _buyOrders
             .OrderByDescending(temp => temp.DateAndTimeOfOrder)
             .Select(temp => temp.ToBuyOrderResponse()).ToList();
        }

        public async Task<List<SellOrderResponse>> GetSellOrders()
        {
            return _sellOrders
             .OrderByDescending(temp => temp.DateAndTimeOfOrder)
             .Select(temp => temp.ToSellOrderResponse()).ToList();
        }
    }
}
