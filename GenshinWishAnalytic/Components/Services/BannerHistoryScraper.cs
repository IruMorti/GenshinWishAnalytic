using GenshinWishAnalytic.Components.Models;
using HtmlAgilityPack;

namespace GenshinWishAnalytic.Components.Services
{
    public class BannerHistoryScraper
    {
        private readonly NotificationService _notify;

        public BannerHistoryScraper(NotificationService notify)
            => _notify = notify;

        public async Task<BannerHistory> Load(GachaType gachaType)
        {
            if (gachaType is not (GachaType.CharacterBanner or GachaType.WeaponBanner))
                return new();

            Uri uri = gachaType is GachaType.CharacterBanner
                ? new("https://genshin-builds.com/en/banners/characters")
                : new("https://genshin-builds.com/en/banners/weapons");

            using HttpClient client = new();
            client.Timeout = TimeSpan.FromSeconds(3);

            BannerHistory bannerHistory = new()
            {
                GachaType = gachaType
            };

            try
            {
                var response = await client.GetAsync(uri);
                string html = await response.Content.ReadAsStringAsync();

                HtmlDocument document = new();
                document.LoadHtml(html);

                const string xpath = "//h1[contains(normalize-space(text()), 'Historical')]/following-sibling::div[1]";
                HtmlNode historyDiv = document.DocumentNode.SelectSingleNode(xpath);
                HtmlNodeCollection nods = historyDiv.SelectNodes(".//div[contains(@class, 'grid')]");

                foreach (HtmlNode rowNode in nods)
                    bannerHistory.Data.Add(ParseNode(rowNode));

                return bannerHistory;
            }
            catch (Exception ex)
            {
                _notify.Error(ex.Message);              
            }
            return new();
        }

        private BannerInfo ParseNode(HtmlNode rowNode)
        {
            BannerInfo banner = new();

            if (rowNode != null)
            {
                HtmlNode titleNode = rowNode.SelectSingleNode(".//h3");
                banner.Title = titleNode is not null ? titleNode.InnerText.Trim() : "Unknown title";

                //Date and version
                HtmlNodeCollection badges = rowNode.SelectNodes(".//span[@data-slot='badge']");
                if (badges is not null && badges.Count >= 2)
                {
                    banner.Date = DateTime.Parse(badges[0].InnerText.Split(' ')[0].Trim());
                    banner.Version = badges[1].InnerText.Trim();
                }

                //5 Stars
                HtmlNodeCollection fiveStarNodes = rowNode.SelectNodes(".//div[contains(@class, 'genshin-bg-rarity-5')]//img");

                if (fiveStarNodes is not null)
                {
                    foreach (HtmlNode img in fiveStarNodes)
                    {
                        string name = img.GetAttributeValue("alt", "Unknown").Trim();
                        banner.FiveStars.Add(HtmlEntity.DeEntitize(name));
                    }
                }

                //4 Stars
                HtmlNodeCollection fourStarNodes = rowNode.SelectNodes(".//div[contains(@class, 'genshin-bg-rarity-4')]//img");

                if (fourStarNodes is not null)
                {
                    foreach (HtmlNode img in fourStarNodes)
                    {
                        string name = img.GetAttributeValue("alt", "Unbekannt").Trim();
                        banner.FourStars.Add(HtmlEntity.DeEntitize(name));
                    }
                }
            }
            return banner;
        }
    }
}