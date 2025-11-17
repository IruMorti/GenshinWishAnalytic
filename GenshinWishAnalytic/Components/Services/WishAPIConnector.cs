using GenshinWishAnalytic.Components.Models;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Text.Json;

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

        public async Task CallAPI(GatchaType gatchaType)
        {
            string endId = "0";
            string url = _urlBuilder.GetGenshinWishUrl() ?? string.Empty;
            _context.Data.Clear();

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
                };

                WishHistory data = JsonSerializer.Deserialize<RootResponse>(content, options)?.Data ?? new();
                if (data.List.Count == 0) break;

                _context.Data.AddRange(data.List);
                _context.UpadateContext();
                endId = data.List[^1].Id;              
            }                    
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