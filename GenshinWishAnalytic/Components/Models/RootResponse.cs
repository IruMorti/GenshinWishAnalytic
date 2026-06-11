using GenshinWishAnalytic.Components.Services;

namespace GenshinWishAnalytic.Components.Models
{
    public class RootResponse
    {
        public int Retcode { get; set; } = -1;
        public required WishHistory Data { get; set; }
    }    
}
