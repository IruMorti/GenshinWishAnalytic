using GenshinWishAnalytic.Components.Models;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace GenshinWishAnalytic.Components.Services
{
    public class WishHistoryStorage
    {
        private readonly NotificationService _notify;

        public WishHistoryStorage(NotificationService notify)
            => _notify = notify;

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
                        throw new InvalidDataException("Security check failed: Corrupted data");
                }

                ArchiveData data = JsonSerializer.Deserialize<ArchiveData>(jsonData)
                    ?? throw new JsonException("Failed to read save data");

                bannerHistories = data.BannerHistories;
                wishHistories = data.WishHistories;
                _notify.Success("History loaded from local storage");
                return true;
            }
            catch (FileNotFoundException)
            {
                _notify.Warning("No history saved yet");
            }
            catch (Exception ex)
            {
                _notify.Error(ex.Message);
            }
            return false;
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