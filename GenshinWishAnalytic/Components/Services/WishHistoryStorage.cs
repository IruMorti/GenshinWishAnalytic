using GenshinWishAnalytic.Components.Models;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace GenshinWishAnalytic.Components.Services
{
    public class WishHistoryStorage
    {
        FileInfo _file = new(Path.Combine(Environment.CurrentDirectory, "Wishes", "History.json"));

        public bool Save(List<WishHistory> wishHistories, List<BannerHistory> bannerHistories)
        {
            try
            {
                if (_file.Exists is false)
                    CreateFileLocation();

                string wishJson = JsonSerializer.Serialize(wishHistories);
                string bannerJson = JsonSerializer.Serialize(bannerHistories);
                         
                ArchiveData archiveData = new()
                {
                    IntegrityHash = GetHash(wishJson + bannerJson),
                    LastUpdated = DateTime.Now,
                    WishHistories = wishHistories,
                    BannerHistories = bannerHistories,
                };

                string jsonData = JsonSerializer.Serialize(archiveData);
                File.WriteAllText(_file.FullName, jsonData);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Load(out List<WishHistory> wishHistories, out List<BannerHistory> bannerHistories)
        {          
            bannerHistories = [];
            wishHistories = [];

            try
            {
                if (_file.Exists is false)
                    throw new FileNotFoundException();

                string jsonData = File.ReadAllText(_file.FullName);
       
                using (JsonDocument doc = JsonDocument.Parse(jsonData))
                {
                    var root = doc.RootElement;
                    string savedHash = root.GetProperty("IntegrityHash").GetString() ?? "";
               
                    string rawWishes = root.GetProperty("WishHistories").GetRawText();
                    string rawBanners = root.GetProperty("BannerHistories").GetRawText();

                    if (savedHash.Equals(GetHash(rawWishes + rawBanners)) is false)
                        throw new InvalidDataException("Hash-Prüfung fehlgeschlagen: Daten manipuliert!");
                }

                ArchiveData data = JsonSerializer.Deserialize<ArchiveData>(jsonData)
                    ?? throw new JsonException();

                bannerHistories = data.BannerHistories;
                wishHistories = data.WishHistories;
                return true;
            }
            catch
            {
                return false;
            }
        }

        private string GetHash(string data)
        {
            byte[] bytesToHash = Encoding.UTF8.GetBytes(data);
            return Convert.ToHexString(SHA512.HashData(bytesToHash));
        }

        private void CreateFileLocation()
        {
            if (_file.Exists)
                return;

            if (_file.Directory?.Exists is false)
                _file.Directory.Create();

            _file.Create().Close();
        }
    }
}