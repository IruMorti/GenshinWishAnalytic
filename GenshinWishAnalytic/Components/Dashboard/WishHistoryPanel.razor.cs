using GenshinWishAnalytic.Components.Models;
using MudBlazor;

namespace GenshinWishAnalytic.Components.Dashboard
{
    public partial class WishHistoryPanel
    {
        private string _searchString = string.Empty;
        private MudTable<GachaItem>? _table;
        private bool _highlightingEnabled = false;

        private string GetRowClass(GachaItem item, int index)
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

        private bool FilterFunc(GachaItem item)
            => string.IsNullOrWhiteSpace(_searchString)
            || item.Rank_Type.ToString().Equals(_searchString)
            || item.Name.Contains(_searchString, StringComparison.InvariantCultureIgnoreCase);
    }
}
