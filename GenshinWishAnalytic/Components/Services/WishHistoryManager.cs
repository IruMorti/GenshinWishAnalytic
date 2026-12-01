using GenshinWishAnalytic.Components.Models;

namespace GenshinWishAnalytic.Components.Services
{
    public class WishHistoryManager
    {
        private readonly WishAppState _context;
        private readonly WishAPIConnector _connector;
        private readonly WishHistoryStorage _storage;
        private readonly BannerHistoryScraper _bannerHistoryScraper;
        private readonly NotificationService _notify;
        private readonly Dictionary<GachaType, WishHistory> _wishHistory = [];
        private readonly Dictionary<GachaType, BannerHistory> _bannerHistory = [];
        private Task _loadingTask = Task.CompletedTask;
        public string? Version => GetBannerVersion();
        public uint? UID => GetUID();

        public WishHistoryManager(WishAppState context, WishAPIConnector connector, WishHistoryStorage storage, BannerHistoryScraper bannerHistoryScraper, NotificationService notify)
        {
            _context = context;
            _connector = connector;
            _storage = storage;
            _bannerHistoryScraper = bannerHistoryScraper;
            _notify = notify;
        }

        public async Task UpdateUiStateAsync(GachaType gachaType)
        {
            await _loadingTask;

            if (_wishHistory.TryGetValue(gachaType, out var wishHistory))
                _context.Wishes = wishHistory.List;

            if (_bannerHistory.TryGetValue(gachaType, out var bannerHistory))
                _context.Banner = bannerHistory.Data;

            if (_bannerHistory.ContainsKey(gachaType) && _wishHistory.ContainsKey(gachaType))
                _context.WishesByBanner = MapWishesToBanners(_bannerHistory[gachaType].Data, _wishHistory[gachaType].List);

            _context.UpdateContext();
        }

        private string? GetBannerVersion()
        {
            var b = _bannerHistory.FirstOrDefault(x => x.Value.Data.Count > 0);
            return b.Value?.Data.FirstOrDefault()?.Version.ToUpper();
        }

        private uint? GetUID()
        {
            var w = _wishHistory.FirstOrDefault(x => x.Value.List.Count > 0);
            return w.Value?.List.FirstOrDefault()?.Uid;
        }

        private async Task LoadAsync()
        {
            var result = await _storage.LoadAsync();
           
            //result.WishHistories.ForEach(w => _wishHistory[w.GachaType] = w);
            //result.BannerHistories.ForEach(b => _bannerHistory[b.GachaType] = b);
            //_context.Wishes = _wishHistory.First().Value.List;
            //_context.UpadateContext();

            await _connector.ConnectAsync();

            if (result.Success is false)
            {
                await FetchAllFromApiAsync();
                return;
            }

            foreach (GachaType gachaType in Enum.GetValues(typeof(GachaType)))
            {
                BannerHistory bannerHistory = result.BannerHistories.FirstOrDefault(b => b.GachaType == gachaType)
                    ?? new() { GachaType = gachaType };

                WishHistory wishHistory = result.WishHistories.FirstOrDefault(w => w.GachaType == gachaType)
                    ?? new() { GachaType = gachaType };

                if (bannerHistory.Data.Count > 0)
                {
                    BannerHistory newBannerHistory = new();
                    if (IsBannerActive(bannerHistory.Data.First()) is false)
                        newBannerHistory = await _bannerHistoryScraper.Load(gachaType);

                    _bannerHistory[gachaType] = newBannerHistory.Data.Count is 0
                        ? bannerHistory : newBannerHistory;
                }
                else
                    _bannerHistory[gachaType] = await _bannerHistoryScraper.Load(gachaType);

                var newWishHistory = await UpdateWishHistoryAsync(wishHistory);
                _wishHistory[gachaType] = newWishHistory.List.Count is 0 ? wishHistory : newWishHistory;
            }
            _storage.Save(_wishHistory.Values.ToList(), _bannerHistory.Values.ToList());
            _connector.Disconnect();
        }

        private bool IsBannerActive(BannerInfo banner)
        {
            int days = (DateTime.Now - banner.Date).Days;
            return days < 20 ? true : false;
        }

        private async Task FetchAllFromApiAsync()
        {
            foreach (GachaType type in Enum.GetValues(typeof(GachaType)))
            {
                _bannerHistory[type] = await _bannerHistoryScraper.Load(type);
                _wishHistory[type] = await _connector.GetAsync(type);
            }
            _storage.Save(_wishHistory.Values.ToList(), _bannerHistory.Values.ToList());
        }

        private async Task<WishHistory> UpdateWishHistoryAsync(WishHistory wishHistory)
        {
            GachaItem? firstGachaItem = wishHistory.List.FirstOrDefault();
            if (firstGachaItem is null)
                return await _connector.GetAsync(wishHistory.GachaType);

            var newHistory = await _connector.GetAsync(wishHistory.GachaType, firstGachaItem.Id);
            newHistory.List.Reverse();

            foreach (GachaItem gachaItem in newHistory.List)
            {
                bool alreadyExists = wishHistory.List.Any(w =>
                    w.Name == gachaItem.Name &&
                    w.Id == gachaItem.Id &&
                    w.DateTime == gachaItem.DateTime);
                
                if (alreadyExists is false)
                    wishHistory.List.Insert(0, gachaItem);            
            }
            return wishHistory;
        }

        private Dictionary<BannerInfo, List<GachaItem>> MapWishesToBanners(List<BannerInfo> banners, List<GachaItem> wishes)
        {
            Dictionary<BannerInfo, List<GachaItem>> wishesByBanner = [];

            for (int b = 0; b + 1 < banners.Count; b++)
            {
                List<GachaItem> items = [];

                for (int w = 0; w < wishes.Count; w++)
                {
                    DateTime currentBannerDate = banners[b].Date;
                    DateTime nextBannerDate = b - 1 < 0 ? DateTime.Now : banners[b - 1].Date;

                    if (currentBannerDate < wishes[w].DateTime && nextBannerDate > wishes[w].DateTime)
                        items.Add(wishes[w]);
                }
                wishesByBanner[banners[b]] = items;
            }
            return wishesByBanner;
        }

        public Task RefreshAsync()
            => LoadAsync();
        
        public void Initialize()
            => _loadingTask = LoadAsync();        
    }
}