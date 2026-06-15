using GenshinWishAnalytic.Components.Services;

namespace GenshinWishAnalytic.Components.Models
{
    public class WishHistory
    {       
        public GachaType GachaType { get; set; } = GachaType.PermanentBanner;
        public List<GachaItem> List { get; set; } = [];
    }

    public class GachaItem
    {
        public required uint Uid { get; set; }
        public required ulong Id { get; set; }
        public required string Time { get; set; }
        public DateTime DateTime 
        { 
            get => DateTime.Parse(Time); 
            set => Time = value.ToString(); 
        }

        public required string Name { get; set; }
        public required string Item_Type { get; set; }
        public required uint Rank_Type { get; set; }
    }
}
