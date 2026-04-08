using Microsoft.Extensions.Configuration;
using Stock_Management_System.ServiceContracts;
using System.Net.Http;
using System.Text.Json;

namespace Stock_Management_System.Services
{
    public class FinnhubService : IFinnhubService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        public FinnhubService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<Dictionary<string, object>?> GetCompanyProfile(string stockSymbol)
        {
            using(HttpClient httpClient = _httpClientFactory.CreateClient())
            {
                HttpRequestMessage httpRequestMessage = new HttpRequestMessage()
                {
                    RequestUri = new Uri($" https://finnhub.io/api/v1/stock/profile2?symbol={stockSymbol}&token={_configuration["FinnhubToken"]}"),
                    Method = HttpMethod.Get
                };
                HttpResponseMessage httpResponseMessage = await httpClient.SendAsync(httpRequestMessage);
                Stream stream = httpResponseMessage.Content.ReadAsStream();
                StreamReader reader = new StreamReader(stream);
                string response = reader.ReadToEnd();
                Dictionary<string, Object>? dictionary = JsonSerializer.Deserialize<Dictionary<string, Object>?>(response);
                if (dictionary == null)
                {
                    throw new InvalidOperationException("No data from finnhub server");
                }
                if (dictionary.ContainsKey("error"))
                {
                    throw new InvalidOperationException(dictionary["error"].ToString());
                }
                return dictionary;
            }
        }

        public async Task<Dictionary<string, object>?> GetStockPriceQuote(string symbolName)
        {
            using (HttpClient httpClient = _httpClientFactory.CreateClient())
            {
                HttpRequestMessage httpRequestMessage = new HttpRequestMessage()
                {
                    RequestUri = new Uri($"https://finnhub.io/api/v1/quote?symbol={symbolName}&token={_configuration["FinnhubToken"]}"),
                    Method = HttpMethod.Get
                };
                HttpResponseMessage httpResponseMessage = await httpClient.SendAsync(httpRequestMessage);
                Stream stream = httpResponseMessage.Content.ReadAsStream();
                StreamReader reader = new StreamReader(stream);
                string response = reader.ReadToEnd();
                Dictionary<string, object>? dictionary = JsonSerializer.Deserialize<Dictionary<string, object>?>(response);
                if (dictionary == null)
                {
                    throw new InvalidOperationException("No data from finnhub server");
                }
                if (dictionary.ContainsKey("error"))
                {
                    throw new InvalidOperationException(dictionary["error"].ToString());
                }
                return dictionary;
            }
        }
    }
}
