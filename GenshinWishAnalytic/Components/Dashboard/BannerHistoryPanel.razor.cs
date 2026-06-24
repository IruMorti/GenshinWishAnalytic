using GenshinWishAnalytic.Components.Models;
using MudBlazor;

namespace GenshinWishAnalytic.Components.Dashboard
{
    public partial class BannerHistoryPanel
    {
        private string _searchString = string.Empty;
        private MudTable<BannerInfo>? _table;

        private bool FilterFunc(BannerInfo item)
            => string.IsNullOrEmpty(_searchString)
            || item.Version.Contains(_searchString)
            || item.FiveStars.Any(x => x.Contains(_searchString, StringComparison.OrdinalIgnoreCase))
            || item.Date.ToString().Contains(_searchString);
    }
}
