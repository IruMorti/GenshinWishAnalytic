using GenshinWishAnalytic.Components.Models;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace GenshinWishAnalytic.Components.Services
{       
    internal class WishHistoryStorage
    {
        private FileInfo _file = new(Path.Combine(Environment.CurrentDirectory, "Wishs", "History.json"));

        public void Save(List<WishHistory> wishs, List<BannerHistory> banners)
        {
            ArchiveData archiveData = new()
            {                
                IntegrityHash = GetHash(wishs, banners),
                LastUpdated = DateTime.Now,
                WishHistories = wishs,
                BannerHistories = banners,
            };

            
        }

        public bool Load(out ArchiveData data)
        {
            data = new();
            return false;
        }

        private void CreateFileLocation(string filename)
        {
            var file = new FileInfo(Path.Combine(Path.Combine(Environment.CurrentDirectory, "Wishs", filename)));
            
            if (file.Exists)
                return;

            if (file.Directory?.Exists is false)
                file.Directory.Create();

            file.Create().Close();
        }

        private string GetHash(List<WishHistory> wishs, List<BannerHistory> banners)
        {        
            var options = new JsonSerializerOptions
            {
                WriteIndented = false
            };

            string wishJson = JsonSerializer.Serialize(wishs, options);
            string bannerJson = JsonSerializer.Serialize(banners, options);

            using var memoryStream = new MemoryStream();
            using (var writer = new StreamWriter(memoryStream, Encoding.UTF8, leaveOpen: true))
            {
                writer.Write(wishJson);
                writer.Write(bannerJson);
                writer.Flush();
            }
            memoryStream.Position = 0;
           
            byte[] hash = SHA512.HashData(memoryStream.GetBuffer().AsSpan(0, (int)memoryStream.Length));
            return Convert.ToHexString(hash);
        }

        private bool CheckIntegrity(ArchiveData data)
        {
            throw new NotImplementedException();
        }
    }
}
