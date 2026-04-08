namespace Stock_Management_System.ServiceContracts
{
    public interface IFinnhubService
    {
        Task<Dictionary<string, object>?> GetStockPriceQuote(string symbolName);
        Task<Dictionary<string, object>?> GetCompanyProfile(string stockSymbol);
    }
}
