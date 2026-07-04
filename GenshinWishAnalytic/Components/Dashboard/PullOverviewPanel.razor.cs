using MudBlazor;

namespace GenshinWishAnalytic.Components.Dashboard
{   
    public partial class PullOverviewPanel
    {
        private IEnumerable<ChartData> GetChartSeries()
        {
            return ApiDataContext.Banner.Count > 0
                ? ChartSeriesWishesByBanner()
                : ChartSeriesWishesByDate();
        }

        private IEnumerable<ChartData> ChartSeriesWishesByDate()
        {         
            var items = ApiDataContext.Wishes
                .GroupBy(i => new { Year = i.DateTime.Year, Month = i.DateTime.Month })
                .ToList();

            if (items.Count is 0)
                return [];
          
            List<ChartData> data = [];           
            double max = items.Max(g => g.Count()) / 100.0;

            foreach (var group in items)
            {
                int count = group.Count();
                DateTime tempDate = new DateTime(group.Key.Year, group.Key.Month, 1);

                data.Add(new ChartData()
                {                  
                    Label = tempDate.ToString("MMMM yyyy"),
                    Count = count,
                    Value = count / max
                });
            }
            return data;
        }

        private IEnumerable<ChartData> ChartSeriesWishesByBanner()
        {
            var wishesByBanner = ApiDataContext.WishesByBanner;
            if (wishesByBanner.Values.Count is 0)
                return [];

            List<ChartData> data = [];
            double max = wishesByBanner.Values.Max(x => x.Count) / 100.0;
            
            foreach (var kv in wishesByBanner)
            {
                if (kv.Value.Count is 0)
                    continue;

                data.Add(new ChartData()
                {
                    Label = $"{string.Join(" / ", kv.Key.FiveStars)} ({kv.Key.Version})",
                    Count = kv.Value.Count,
                    Value = kv.Value.Count / max
                });
            }
            return data;
        }
    }

    public struct ChartData 
    { 
        public string Label { get; set; }
        public int Count { get; set; }
        public double Value { get; set; }
    }
}