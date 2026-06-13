using GenshinWishAnalytic.Components.Models;
using Microsoft.UI.Xaml.Controls;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GenshinWishAnalytic.Components.Services
{
    public class WishAPIConnector
    {
        private readonly ApiDataContext _context;
        private readonly UrlBuilder _urlBuilder;
   
        public WishAPIConnector(ApiDataContext context, UrlBuilder urlBuilder)
        {
            _context = context;
            _urlBuilder = urlBuilder;
        }

        public Task<WishHistory> CallAPI(GatchaType gatchaType)
            => CallAPI(gatchaType, 0);

        public async Task<WishHistory> CallAPI(GatchaType gatchaType, ulong stopAtId)
        {
            ulong endId = 0;
            string url = await FetchValidAuthKey();
            WishHistory wishHistory = new() { GatchaType = gatchaType };

            while (true)
            {
                string apiUrl = $"{url}&gacha_type={(int)gatchaType}&end_id={endId}";
                using HttpClient client = new();

                var response = await client.GetAsync(apiUrl);
                Console.WriteLine($"Status: {response.StatusCode} Url: {url}");
                if (response.IsSuccessStatusCode is false) break;
                
                string content = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    NumberHandling = JsonNumberHandling.AllowReadingFromString
                };

                RootResponse? root = JsonSerializer.Deserialize<RootResponse>(content, options);
                WishHistory data = root?.Data ?? new();
                
                if (data.List.Count == 0) break;

                wishHistory.List.AddRange(data.List);  
                wishHistory.GatchaType = gatchaType;

                if (data.List.FirstOrDefault()?.Id == stopAtId) break;
                endId = data.List[^1].Id;
            } 
            return wishHistory;
        }

        private async Task<string> FetchValidAuthKey()
        {
            var tiemr = new PeriodicTimer(TimeSpan.FromSeconds(5));
            do 
            {
                if (_urlBuilder.GetGenshinWishUrl(out string url))
                    return url;
            } while (await tiemr.WaitForNextTickAsync());

            return string.Empty;
        }
    }

    public enum GatchaType
    {
        BegginerBanner = 100,
        PermanentBanner = 200,
        CharacterBanner = 301,
        WeaponBanner = 302,
        ChronicledBanner = 500
    }
}