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

        //private List<ChartSeries> ChartSeriesWishesByDate()
        //{
        //    var items = ApiDataContext.Wishes
        //        .GroupBy(i =>
        //        {
        //            var date = i.DateTime;
        //            return new { Year = date.Year, Month = date.Month };
        //        })
        //        .OrderByDescending(g => g.Key.Year)
        //        .ThenByDescending(g => g.Key.Month)
        //        .Reverse().ToList();

        //    _xAxisLabels = items.Select(i => $"{i.Key.Year}-{i.Key.Month:D2}").ToArray();

        //    return new List<ChartSeries>() {new()
        //    {
        //        Data = items.Select(i => (double)i.Count()).ToArray(),
        //    }};
        //}

        //private List<ChartSeries> ChartSeriesWishesByBanner()
        //{
        //    var wishesByBanners = ApiDataContext.WishesByBanner;
        //    List<string> labels = [];
        //    List<double> wishes = [];

        //    foreach (var wb in wishesByBanners)
        //    {
        //        if (wb.Value.Count is 0)
        //            continue;

        //        labels.Add(string.Join("\r", wb.Key.FiveStars));
        //        wishes.Add(wb.Value.Count);
        //    }

        //    _xAxisLabels = labels.ToArray();
        //    return new List<ChartSeries>() {new()
        //    {
        //        Data = wishes.ToArray(),
        //    }};
        //}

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
                    Label = string.Join(" / ", kv.Key.FiveStars),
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