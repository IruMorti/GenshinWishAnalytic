namespace GenshinWishAnalytic.Components.Dashboard
{
    public partial class PullChancePanel
    {
        private PullData[] GetPullData()
        {
            if (ApiDataContext.Wishes.Count == 0)
                return [];

            List<PullData> data = [];
            foreach (int rank in new int[] { 5, 4 })
            {
                int items = ApiDataContext.Wishes.FindAll(i => i.Rank_Type == rank).Count;

                data.Add(new PullData
                {
                    Rank = rank,
                    PullRate = items > 0 ? Math.Round((items / (double)ApiDataContext.Wishes.Count) * 100, 1) : 0,
                    AvgPulls = items > 0 ? ApiDataContext.Wishes.Count / items : 0,
                });
            }
            return [.. data];
        }
    }

    public struct PullData
    {
        public int Rank { get; set; }
        public double PullRate { get; set; }
        public int AvgPulls { get; set; }
    }
}