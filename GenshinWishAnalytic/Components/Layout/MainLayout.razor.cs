using GenshinWishAnalytic.Components.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace GenshinWishAnalytic.Components.Layout
{
    public partial class MainLayout
    {
        private MudTheme _theme = new MudTheme()
        {
            PaletteDark = new PaletteDark()
            {
                Primary = "#AB47BC",
                Secondary = "#BB86FC",
                Tertiary = "#03DAC6",

                Background = "#121212",
                Surface = "#1E1E1E",

                AppbarBackground = "#1C1C1C",
                DrawerBackground = "#181818",

                TextPrimary = "#FFFFFF",
                TextSecondary = "#B3B3B3",

                Info = "#4FC3F7",
                Success = "#81C784",
                Warning = "#FFB74D",
                Error = "#EF5350",

                ActionDefault = "#FFFFFF",
                ActionDisabled = "#666666",
                ActionDisabledBackground = "#333333"
            },

            PaletteLight = new PaletteLight()
            {
                AppbarBackground = "#FFFFFF",
                AppbarText = "#000000",
            }
        };

        private bool _isDarkMode = true;
        private string modeIcon => _isDarkMode ? Icons.Material.Outlined.DarkMode : Icons.Material.Outlined.LightMode;
        private void ToggleDark() => _isDarkMode = !_isDarkMode;
        private GachaType _selectedBanner = GachaType.CharacterBanner;
        private bool _isLoading = false;
        
        [Inject] public WishHistoryManager? WishHistoryManager { get; set; }

        private async Task ValueChanged(GachaType type)
        {
            _selectedBanner = type;
            _isLoading = true;
            if (WishHistoryManager is not null)                           
                await WishHistoryManager.UpdateUiStateAsync(type);
            
            _isLoading = false;
            StateHasChanged();
        }

        private async void Reload()
        {
            _isLoading = true;
            if (WishHistoryManager is not null)
            {
                await WishHistoryManager.RefreshAsync();
                await WishHistoryManager.UpdateUiStateAsync(_selectedBanner);
            }            
            _isLoading = false;
            StateHasChanged();
        }

        protected override async void OnInitialized()
        {
            WishHistoryManager?.Initialize();
            await ValueChanged(_selectedBanner);
        }
    }
}
