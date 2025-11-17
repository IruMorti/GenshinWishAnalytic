namespace GenshinWishAnalytic.Components.Models
{
    public class RootResponse
    {
        public required WishHistory Data { get; set; }
    }

    public class WishHistory
    {
        public string Size { get; set; } = string.Empty;
        public string Total { get; set; } = string.Empty;
        public List<GachaItem> List { get; set; } = [];
    }

    public class GachaItem
    {
        public string Uid { get; set; } = string.Empty;
        public string Id { get; set; } = string.Empty;
        public string Gacha_Type { get; set; } = string.Empty;
        public string Count { get; set; } = string.Empty;
        public string Time { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Item_Type { get; set; } = string.Empty;
        public string Rank_Type { get; set; } = string.Empty;
    }
}
