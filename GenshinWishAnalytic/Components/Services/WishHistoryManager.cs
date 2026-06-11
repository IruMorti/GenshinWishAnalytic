using GenshinWishAnalytic.Components.Models;

namespace GenshinWishAnalytic.Components.Services
{
    public class WishHistoryManager
    {
        private readonly ApiDataContext _context;
        private readonly WishAPIConnector _connector;
        private readonly BannerHistoryScraper _bannerHistoryScraper;
        private readonly Dictionary<GatchaType, WishHistory> _wishHistory = [];
        private readonly Dictionary<GatchaType, BannerHistory> _bannerHistory = [];

        public WishHistoryManager(ApiDataContext context, WishAPIConnector connector, BannerHistoryScraper bannerHistoryScraper)
        {
            _context = context;
            _connector = connector;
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
        }

        public void Reload()
        { }

        public async void Initialize()
        {
            foreach (GatchaType type in Enum.GetValues(typeof(GatchaType)))
            {
                //_wishHistory[type] = await _connector.CallAPI(type);
                //_bannerHistory[type] = await _bannerHistoryScraper.Load(type);
            }
        }
    }
}
