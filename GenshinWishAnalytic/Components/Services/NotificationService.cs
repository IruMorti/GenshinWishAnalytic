using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace GenshinWishAnalytic.Components.Services
{
    public class NotificationService
    {

        private ISnackbar _snackbar;

        public NotificationService(ISnackbar snackbar)
        {
            _snackbar = snackbar;
            _snackbar.Configuration.SnackbarVariant = Variant.Text;
            _snackbar.Configuration.MaxDisplayedSnackbars = 2;
            _snackbar.Configuration.VisibleStateDuration = 2000;
            _snackbar.Configuration.PositionClass = Defaults.Classes.Position.BottomRight;
        }

        public void Error(string text)
        {
            _snackbar.Add(text, Severity.Error, s =>
            {               
                s.ShowCloseIcon = false;
            });
        }

        public void Success(string text)
        {
            _snackbar.Add(text, Severity.Success, s =>
            {
                s.Icon = Icons.Material.Filled.Check;
                s.ShowCloseIcon = false;
            });
        }

        public void Warning(string text)
        {
            _snackbar.Add(text, Severity.Warning, s =>
            {               
                s.ShowCloseIcon = false;
            });
        }

        public void Info(string text)
        {
            _snackbar.Add(text, Severity.Info, s =>
            {               
                s.ShowCloseIcon = false;
            });
        }
    }
}
