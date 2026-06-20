using GenshinWishAnalytic.Components.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GenshinWishAnalytic.Components.Services
{
    public class WishAPIConnector
    {
        private readonly UrlBuilder _urlBuilder;
        private readonly NotificationService _notify;
        private HttpClient _client = new();
        private string _apiUrl = string.Empty;
        
        public WishAPIConnector(UrlBuilder urlBuilder, NotificationService notify)
        {
            _urlBuilder = urlBuilder;
            _notify = notify;
        }

        public async Task ConnectAsync()
        {
            _apiUrl = await _urlBuilder.FetchApiUrlAsync();
            _client = new();
        }

        public void Disconnect()
            => _client.Dispose();

        public Task<WishHistory> GetAsync(GachaType gachaType)
            => GetAsync(gachaType, 0);

        public async Task<WishHistory> GetAsync(GachaType gachaType, ulong stopAtId)
        {
            ulong endId = 0;
            WishHistory wishHistory = new();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                NumberHandling = JsonNumberHandling.AllowReadingFromString
            };

            try
            {              
                while (true)
                {
                    string apiUrl = $"{_apiUrl}&gacha_type={(int)gachaType}&end_id={endId}";

                    var response = await _client.GetAsync(apiUrl);
                    if (response.IsSuccessStatusCode is false) break;

                    string content = await response.Content.ReadAsStringAsync();
                    RootResponse? root = JsonSerializer.Deserialize<RootResponse>(content, options);

                    if (root?.Data?.List == null || root.Data.List.Count == 0) 
                        break;

                    var currentBatch = root.Data.List;
                    int stopIndex = currentBatch.FindIndex(x => x.Id == stopAtId);

                    if (stopIndex >= 0)
                    {
                        wishHistory.List.AddRange(currentBatch.Take(stopIndex));
                        break;
                    }

                    wishHistory.List.AddRange(currentBatch);
                    endId = currentBatch[^1].Id;

                    await Task.Delay(200);
                }
            }
            catch (Exception ex)
            {
                _notify.Error(ex.Message);
            }
            wishHistory.GachaType = gachaType;
            return wishHistory;
        }
    }
}