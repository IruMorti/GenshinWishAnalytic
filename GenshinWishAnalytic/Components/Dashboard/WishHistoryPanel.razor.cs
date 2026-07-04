using GenshinWishAnalytic.Components.Models;
using MudBlazor;

namespace GenshinWishAnalytic.Components.Dashboard
{
    public partial class WishHistoryPanel
    {
        private string _searchString = string.Empty;
        private MudTable<WishHistoryItem>? _table;
        private bool _highlightingEnabled = false;

        private IEnumerable<WishHistoryItem> GetWishHistory()
        {
            var wishes = ApiDataContext.Wishes;
            if (wishes.Count == 0)
                return [];
       
            List<WishHistoryItem> data = new(wishes.Count);

            int pityCounter = 1;

            for (int i = wishes.Count - 1; i >= 0; i--)
            {
                var w = wishes[i];

                var item = new WishHistoryItem
                {
                    Name = w.Name,
                    Item_Type = w.Item_Type,
                    Rank_Type = (int)w.Rank_Type,
                    DateTime = w.DateTime,
                    Pity = pityCounter++
                };

                if (item.Rank_Type == 5)                
                    pityCounter = 1;
                
                data.Insert(0, item);
            }
            return data;
        }

        private string GetRowClass(WishHistoryItem item, int index)
        {
            if (_highlightingEnabled is false)
                return string.Empty;

            return item.Rank_Type switch
            {
                4 => "row-epic",
                5 => "row-legendary",
                _ => ""
            };
        }

        private bool FilterFunc(WishHistoryItem item)
            => string.IsNullOrWhiteSpace(_searchString)
            || item.Rank_Type.ToString().Equals(_searchString)
            || item.DateTime.ToString("yyyy").Equals(_searchString)
            || item.Name.Contains(_searchString, StringComparison.InvariantCultureIgnoreCase);
    }
}

public struct WishHistoryItem
{
    public string Name { get; set; }
    public int Pity { get; set; }
    public string Item_Type { get; set; }
    public DateTime DateTime { get; set; }
    public int Rank_Type { get; set; }
}
