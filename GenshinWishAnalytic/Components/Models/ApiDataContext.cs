namespace GenshinWishAnalytic.Components.Models
{
    public class ApiDataContext
    {
        public event EventHandler? StateChanged;

        private List<GachaItem> _data = [];
        public List<GachaItem> Data
        {
            get => _data;
            set
            {
                _data = value;
                StateChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public void UpadateContext() => StateChanged?.Invoke(this, EventArgs.Empty);
    }
}
