using GenshinWishAnalytic.Components.Models;
using MudBlazor;
using System.Globalization;

namespace GenshinWishAnalytic.Components.Dashboard
{
    public partial class PullOverviewPanel
    {
        private ChartOptions _options = new()
        {
            ShowLegend = false,
            MaxNumYAxisTicks = 6,
            YAxisTicks = 2,           
        };

        private string[] _xAxisLabels = [];

        private List<ChartSeries> GetChartSeries()
        {
            var items = ApiDataContext.Data
                .GroupBy(i => {
                    var date = DateTime.Parse(i.Time);
                    return new { Year = date.Year, Month = date.Month };
                })
                .OrderByDescending(g => g.Key.Year)
                .ThenByDescending(g => g.Key.Month)
                .Reverse().ToList();

            _xAxisLabels = items.Select(i => $"{i.Key.Year}-{i.Key.Month:D2}").ToArray();

            return new List<ChartSeries>() {new()
            {
                Data = items.Select(i => (double)i.Count()).ToArray(),
            }};
        }
    }
}
