using GenshinWishAnalytic.Components.Services;

namespace GenshinWishAnalytic.Components.Models
{
    internal class ArchiveData
    {
        public ulong Uid { get; set; }
        public string IntegrityHash { get; set; } = string.Empty;
        public DateTime LastUpdated { get; set; }

        public List<WishHistory> WishHistories { get; set; } = [];
        public List<BannerHistory> BannerHistories { get; set; } = [];
    }
}
