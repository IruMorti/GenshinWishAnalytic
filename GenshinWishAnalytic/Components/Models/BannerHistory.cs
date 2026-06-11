using GenshinWishAnalytic.Components.Services;

namespace GenshinWishAnalytic.Components.Models
{
    public class BannerHistory
    {
        public GatchaType GatchaType { get; set; } = GatchaType.PermanentBanner;
        public List<BannerInfo> Data { get; set; } = [];
    }

    public class BannerInfo
    {
        public string Title { get; set; } = string.Empty;
        public List<string> FiveStars { get; set; } = [];
        public List<string> FourStars { get; set; } = [];
        public string Version { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.MinValue;
    }
}
