using ServiceContracts;
using ServiceContracts.DTO;
using Services;

namespace Tests
{
    public class StocksServiceTest
    {
        private readonly IStocksService _stocksService;
        public StocksServiceTest()
        {
            _stocksService = new StocksService();
        }
        #region CreateBuyOrder
        [Fact]
        public async Task CreateBuyOrder_RequestIsNull_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(async () => await _stocksService.CreateBuyOrder(null));
        }
        [Fact]
        public async Task CreateBuyOrder_QuantityIsLessThanOne_ShouldThrowArgumentException()
        {
            // Arrange
            BuyOrderRequest buyOrderRequest = new BuyOrderRequest();
            buyOrderRequest.Quantity = 0;
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () => await _stocksService.CreateBuyOrder(buyOrderRequest));
        }
        [Fact]
        public async Task CreateBuyOrder_QuantityIsGreaterThan100000_ShouldThrowArgumentException()
        {
            // Arrange
            BuyOrderRequest buyOrderRequest = new BuyOrderRequest();
            buyOrderRequest.Quantity = 100001;
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () => await _stocksService.CreateBuyOrder(buyOrderRequest));
        }
        [Fact]
        public async Task CreateBuyOrder_PriceIsLessThanOne_ShouldThrowArgumentException()
        {
            // Arrange
            BuyOrderRequest buyOrderRequest = new BuyOrderRequest();
            buyOrderRequest.Quantity = 10;
            buyOrderRequest.Price = 0;
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () => await _stocksService.CreateBuyOrder(buyOrderRequest));
        }
        [Fact]
        public async Task CreateBuyOrder_PriceIsGreaterThan10000_ShouldThrowArgumentException()
        {
            // Arrange
            BuyOrderRequest buyOrderRequest = new BuyOrderRequest();
            buyOrderRequest.Quantity = 10;
            buyOrderRequest.Price = 10001;
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () => await _stocksService.CreateBuyOrder(buyOrderRequest));
        }
        [Fact]
        public async Task CreateBuyOrder_StockSymbolIsNull_ShouldThrowArgumentException()
        {
            // Arrange
            BuyOrderRequest buyOrderRequest = new BuyOrderRequest()
            {
                Quantity = 1,
                Price = 10,
                StockSymbol = null,
            };          
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () => await _stocksService.CreateBuyOrder(buyOrderRequest));
        }
        [Fact]
        public async Task CreateBuyOrder_DateAndTimeOfOrderIsOlderThanJan1_2000_ShouldThrowArgumentException()
        {
            // Arrange
            BuyOrderRequest buyOrderRequest = new BuyOrderRequest()
            {
                Quantity = 1,
                Price = 10,
                StockSymbol = "MSFT",
                DateAndTimeOfOrder = DateTime.Parse("1999-12-31")
            };
            
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () => await _stocksService.CreateBuyOrder(buyOrderRequest));
        }
#endregion
        #region CreateSellOrder
        [Fact]
        public async Task CreateSellOrder_RequestIsNull_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(async () => await _stocksService.CreateSellOrder(null));
        }
        [Fact]
        public async Task CreateSellOrder_QuantityIsLessThanOne_ShouldThrowArgumentException()
        {
            // Arrange
            SellOrderRequest sellOrderRequest = new SellOrderRequest();
            sellOrderRequest.Quantity = 0;
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () => await _stocksService.CreateSellOrder(sellOrderRequest));
        }
        [Fact]
        public async Task CreateSellOrder_QuantityIsGreaterThan100000_ShouldThrowArgumentException()
        {
            // Arrange
            SellOrderRequest sellOrderRequest = new SellOrderRequest();
            sellOrderRequest.Quantity = 100001;
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () => await _stocksService.CreateSellOrder(sellOrderRequest));
        }
        [Fact]
        public async Task CreateSellOrder_PriceIsLessThanOne_ShouldThrowArgumentException()
        {
            // Arrange
            SellOrderRequest sellOrderRequest = new SellOrderRequest();
            sellOrderRequest.Quantity = 10;
            sellOrderRequest.Price = 0;
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () => await _stocksService.CreateSellOrder(sellOrderRequest));
        }
        [Fact]
        public async Task CreateSellOrder_PriceIsGreaterThan10000_ShouldThrowArgumentException()
        {
            // Arrange
            SellOrderRequest sellOrderRequest = new SellOrderRequest();
            sellOrderRequest.Quantity = 10;
            sellOrderRequest.Price = 10001;
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () => await _stocksService.CreateSellOrder(sellOrderRequest));
        }
        [Fact]
        public async Task CreateSellOrder_StockSymbolIsNull_ShouldThrowArgumentException()
        {
            // Arrange
            SellOrderRequest sellOrderRequest = new SellOrderRequest()
            {
                Quantity = 1,
                Price = 10,
                StockSymbol = null,
            };
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () => await _stocksService.CreateSellOrder(sellOrderRequest));
        }
        [Fact]
        public async Task CreateSellOrder_DateAndTimeOfOrderIsOlderThanJan1_2000_ShouldThrowArgumentException()
        {
            // Arrange
            SellOrderRequest sellOrderRequest = new SellOrderRequest()
            {
                Quantity = 1,
                Price = 10,
                StockSymbol = "MSFT",
                DateAndTimeOfOrder = DateTime.Parse("1999-12-31")
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () => await _stocksService.CreateSellOrder(sellOrderRequest));
        }
        #endregion
        #region GetBuyOrders
        [Fact]
        public async Task GetBuyOrders_DefaultList_ToBeEmpty()
        {
            //Act
            List<BuyOrderResponse> buyOrdersFromGet = await _stocksService.GetBuyOrders();

            //Assert
            Assert.Empty(buyOrdersFromGet);
        }
        [Fact]
        public async Task GetBuyOrders_WithFewBuyOrders_ToBeSuccessful()
        {
            //Arrange

            BuyOrderRequest buyOrderRequest1 = new BuyOrderRequest() { StockSymbol = "MSFT", StockName = "Microsoft", Price = 1, Quantity = 1, DateAndTimeOfOrder = DateTime.Parse("2023-01-01 9:00") };

            BuyOrderRequest buyOrderRequest2 = new BuyOrderRequest() { StockSymbol = "MSFT", StockName = "Microsoft", Price = 1, Quantity = 1, DateAndTimeOfOrder = DateTime.Parse("2023-01-01 9:00") };

            List<BuyOrderRequest> buyOrderRequests = new List<BuyOrderRequest>() { buyOrderRequest1, buyOrderRequest2 };

            List<BuyOrderResponse> buyOrderResponseListFromAdd = new List<BuyOrderResponse>();

            foreach (BuyOrderRequest buyOrderRequest in buyOrderRequests)
            {
                BuyOrderResponse buyOrderResponse = await _stocksService.CreateBuyOrder(buyOrderRequest);
                buyOrderResponseListFromAdd.Add(buyOrderResponse);
            }

            //Act
            List<BuyOrderResponse> buyOrdersListFromGet = await _stocksService.GetBuyOrders();


            //Assert
            foreach (BuyOrderResponse buyOrderResponseFromAdd in buyOrderResponseListFromAdd)
            {
                Assert.Contains(buyOrderResponseFromAdd, buyOrdersListFromGet);
            }
        }

        #endregion




        #region GetSellOrders
        [Fact]
        public async Task GetSellOrders_DefaultList_ToBeEmpty()
        {
            //Act
            List<SellOrderResponse> sellOrdersFromGet = await _stocksService.GetSellOrders();

            //Assert
            Assert.Empty(sellOrdersFromGet);
        }
        [Fact]
        public async Task GetSellOrders_WithFewSellOrders_ToBeSuccessful()
        {
            //Arrange

            SellOrderRequest sellOrderRequest1 = new SellOrderRequest() { StockSymbol = "MSFT", StockName = "Microsoft", Price = 1, Quantity = 1, DateAndTimeOfOrder = DateTime.Parse("2023-01-01 9:00") };

            SellOrderRequest sellOrderRequest2 = new SellOrderRequest() { StockSymbol = "MSFT", StockName = "Microsoft", Price = 1, Quantity = 1, DateAndTimeOfOrder = DateTime.Parse("2023-01-01 9:00") };

            List<SellOrderRequest> sellOrderRequests = new List<SellOrderRequest>() { sellOrderRequest1, sellOrderRequest2 };

            List<SellOrderResponse> sellOrderResponseListFromAdd = new List<SellOrderResponse>();

            foreach (SellOrderRequest sellOrderRequest in sellOrderRequests)
            {
                SellOrderResponse sellOrderResponse = await _stocksService.CreateSellOrder(sellOrderRequest);
                sellOrderResponseListFromAdd.Add(sellOrderResponse);
            }

            //Act
            List<SellOrderResponse> sellOrdersListFromGet = await _stocksService.GetSellOrders();


            //Assert
            foreach (SellOrderResponse sellOrderResponseFromAdd in sellOrderResponseListFromAdd)
            {
                Assert.Contains(sellOrderResponseFromAdd, sellOrdersListFromGet);
            }
        }

        #endregion
    }
}

