using GenshinWishAnalytic.Components.Models;
using System.Threading.Tasks;

namespace GenshinWishAnalytic.Components.Services
{
    public class WishHistoryManager
    {
        private readonly ApiDataContext _context;
        private readonly WishAPIConnector _connector;
        private readonly WishHistoryStorage _storage;
        private readonly BannerHistoryScraper _bannerHistoryScraper;
        private readonly Dictionary<GatchaType, WishHistory> _wishHistory = [];
        private readonly Dictionary<GatchaType, BannerHistory> _bannerHistory = [];

        public WishHistoryManager(ApiDataContext context, WishAPIConnector connector, WishHistoryStorage storage, BannerHistoryScraper bannerHistoryScraper)
        {
            _context = context;
            _connector = connector;
            _storage = storage;
            _bannerHistoryScraper = bannerHistoryScraper;
        }

        public async Task LoadAsync(GatchaType gatchaType)
        {
            if (_wishHistory.ContainsKey(gatchaType) is false)
                _wishHistory[gatchaType] = await _connector.CallAPI(gatchaType);

            _context.Wishes.Clear();
            _context.Wishes.AddRange(_wishHistory[gatchaType].List);

            if (_bannerHistory.ContainsKey(gatchaType) is false)
                _bannerHistory[gatchaType] = await _bannerHistoryScraper.Load(gatchaType);

            _context.Banner.Clear();
            _context.Banner.AddRange(_bannerHistory[gatchaType].Data);
            _context.UpadateContext();
            _storage.Save(_wishHistory.Values.ToList(), _bannerHistory.Values.ToList());

            _context.WishesByBanner = SortWishes(_bannerHistory[gatchaType].Data, _wishHistory[gatchaType].List);
        }

        private bool ValidateBanner(BannerInfo banner)
        {
            int days = (DateTime.Now - banner.Date).Days;
            return days < 20 ? true : false;
        }



        private async Task LoadFromStorage()
        {
            bool loaded = _storage.Load(out List<WishHistory> wishHistory, out List<BannerHistory> bannerHistory);
            
            if (loaded is false)
            {
                await LoadAll();
                return;
            }

            foreach (GatchaType type in Enum.GetValues(typeof(GatchaType)))
            {
                var bHistory = bannerHistory.FirstOrDefault(b => b.GatchaType == type);
                var wHistory = wishHistory.FirstOrDefault(w => w.GatchaType == type);

                if (bHistory is not null)
                {
                    if (bHistory.Data.Count > 0)
                    {
                        _bannerHistory[type] = ValidateBanner(bHistory.Data.First()) is false
                            ? await _bannerHistoryScraper.Load(type) : bHistory;
                    }
                }
                wHistory = wHistory is null ? new() { GatchaType = type } : wHistory;
                _wishHistory[type] = await MergeWishHistory(wHistory);
            }
            _storage.Save(_wishHistory.Values.ToList(), _bannerHistory.Values.ToList());
        }

        private async Task LoadAll()
        {
            foreach (GatchaType type in Enum.GetValues(typeof(GatchaType)))
            {
                _bannerHistory[type] = await _bannerHistoryScraper.Load(type);
                _wishHistory[type] = await _connector.CallAPI(type);
            }
        }

        private async Task<WishHistory> MergeWishHistory(WishHistory wishHistory)
        {
            GachaItem? firstGachaItem = wishHistory.List.FirstOrDefault();
            if (firstGachaItem is null)
                return await _connector.CallAPI(wishHistory.GatchaType);

            var newHistory = await _connector.CallAPI(wishHistory.GatchaType, firstGachaItem.Id);
            foreach (GachaItem gachaItem in newHistory.List)
            {
                bool alreadyExists = wishHistory.List.Any(w =>
                    w.Name == gachaItem.Name &&
                    w.DateTime == gachaItem.DateTime
                );

                if (alreadyExists is false)
                    wishHistory.List.Add(gachaItem);
                else break;
            }
            return wishHistory;
        }

        private Dictionary<BannerInfo, List<GachaItem>> SortWishes(List<BannerInfo> banners, List<GachaItem> wishes)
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

        public async void Reload()
        {
            await LoadFromStorage();
        }

        public async void Initialize()
        {
            await LoadFromStorage();
        }
    }
}
