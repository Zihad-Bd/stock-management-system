using Entities;
using ServiceContracts.DTO;

namespace Stock_Management_System.Models
{
    public class Orders
    {
        internal List<BuyOrderResponse> BuyOrders;
        internal List<SellOrderResponse> SellOrders;
    }
}
