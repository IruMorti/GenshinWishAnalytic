# Genshin Wish Analytics – NextGen

A desktop analytics tool for Genshin Impact Wishes built with **.NET MAUI** and **MudBlazor**.  
Track your pity, analyze pull chances, archive your wish history locally, and see how your pulls map to historical banners.

---

## Features

- **Automatic Authkey Detection:** Automatically monitors your local Genshin Impact web cache and waits until a valid authkey is detected — no manual URL copying required.
- **Local Archiving & Integrity Check:** Saves your wish and banner history locally (`%LocalAppData%\GenshinWishAnalytic\Data\History.json`) with SHA-512 hash verification to detect corrupted or modified files.
- **Incremental Updates:** Only fetches new wishes since your last sync instead of re-downloading your entire history every time.
- **Analytics Dashboard:**
  - **Pity & Pull Chance Panels:** Live overview of your current pity and 4★/5★ probabilities.
  - **Pull Overview:** Maps your wishes directly to the historical banners they were pulled on.
  - **Wishes & Banner Tabs:** Dedicated views for your complete wish history and the historical Character & Weapon banner list (fetched via *genshin-builds.com*).
- **Interactive Notifications:** Built-in status, error, and confirmation notifications (e.g., waiting for game launch or file integrity warnings).

---

## Requirements & Usage (Please Read)

- **Windows only** (currently supports the **Global** server / `hk4e_global`).
- Start **Genshin Wish Analytics**. If no valid authkey is found yet, the app will automatically wait for the game.
- Open **Genshin Impact**, go to the **Wish (Banner)** screen, and click **“History”** at the bottom to generate a fresh authkey.
- Once detected, the tool automatically validates the connection, syncs your new wishes, and updates your local archive.

---

## UI Preview

![UI](./GenshinWishAnalytic/Resources/Images/Dashboard.png)

---

## Built With

- [.NET MAUI](https://github.com/dotnet/maui)
- [MudBlazor](https://github.com/MudBlazor/MudBlazor)
- [HtmlAgilityPack](https://github.com/zzzprojects/html-agility-pack)

---

## License

This project is licensed under the MIT License – see the [LICENSE](./LICENSE) file for details.  
Third-party component licenses can be found in [THIRD_PARTY_NOTICES.md](./THIRD_PARTY_NOTICES.md).