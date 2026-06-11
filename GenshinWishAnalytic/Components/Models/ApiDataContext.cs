using GenshinWishAnalytic.Components.Services;

namespace GenshinWishAnalytic.Components.Models
{
    public class ApiDataContext
    {
        public event EventHandler? StateChanged;

        private List<GachaItem> _wishes = [];
        private List<BannerInfo> _banner = [];
        private Dictionary<BannerHistory, List<GachaItem>> _wishesByBanner = [];

        public List<GachaItem> Wishes
        {
            get => _wishes;
            set
            {
                _wishes = value;
                StateChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public List<BannerInfo> Banner
        {
            get => _banner;
            set
            {
                _banner = value;
                StateChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public Dictionary<BannerHistory, List<GachaItem>> WishesByBanner
        {
            get => _wishesByBanner;
            set
            {
                _wishesByBanner = value;
                StateChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public void UpadateContext() => StateChanged?.Invoke(this, EventArgs.Empty);
    }
}
