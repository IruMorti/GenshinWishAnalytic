namespace GenshinWishAnalytic.Components.Dashboard
{
    public partial class PityPanel
    {
        private PityData[] GetPity()
        {
            List<PityData> data = [];
            foreach (int rank in new int[] { 5, 4 })
            {
                int pity = ApiDataContext.Data.FindIndex(i => i.Rank_Type == rank.ToString());                
                string name = ApiDataContext.Data.FirstOrDefault(i => i.Rank_Type == rank.ToString())?.Name ?? "-";

                data.Add(new PityData
                {
                    Rank = rank,
                    Pity = pity is -1 ? "-" : pity.ToString(),
                    Name = name
                });
            }
            return [.. data];
        }
    }

    public struct PityData
    {
        public string Name { get; set; }
        public string Pity { get; set; }
        public int Rank { get; set; }
    }
}
