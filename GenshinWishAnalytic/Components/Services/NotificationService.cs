using GenshinWishAnalytic.Components.SnackDialogs;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace GenshinWishAnalytic.Components.Services
{
    public class NotificationService
    {
        private ISnackbar _snackbar;
        private Snackbar? _waitingSnackbar = null;

        public NotificationService(ISnackbar snackbar)
        {
            _snackbar = snackbar;
            _snackbar.Configuration.ShowCloseIcon = false;
            _snackbar.Configuration.SnackbarVariant = Variant.Outlined;
            _snackbar.Configuration.MaxDisplayedSnackbars = 2;
            _snackbar.Configuration.VisibleStateDuration = 2000;
            _snackbar.Configuration.PositionClass = Defaults.Classes.Position.BottomRight;
        }

        public void Error(string text)
        {
            _snackbar.Add(text, Severity.Error);
        }

        public void Success(string text)
        {
            _snackbar.Add(text, Severity.Success, s =>
            {
                s.Icon = Icons.Material.Filled.Check;
            });
        }

        public void Warning(string text)
        {
            _snackbar.Add(text, Severity.Warning);
        }

        public void Info(string text)
        {
            _snackbar.Add(text, Severity.Info);
        }

        //Custom notifications
        public Task<bool> ConfirmFileOverwriteAsync()
        {
            TaskCompletionSource<bool> tcs = new();

            Action<bool> handleDecision = (result) =>
            {
                _snackbar.Clear();
                tcs.TrySetResult(result);
            };

            RenderFragment customSnackbar = builder =>
            {
                builder.OpenComponent<IntegrityWarningSnackbar>(0);
                builder.AddAttribute(1, "OnDecision", handleDecision);
                builder.CloseComponent();
            };

            _snackbar.Add(customSnackbar, Severity.Warning, config =>
            {
                config.RequireInteraction = true;                     
            });

            return tcs.Task;
        }

        public void ShowWaitingForGame(bool showWaitingForGame)
        {
            RenderFragment content = builder =>
            {
                builder.OpenComponent<WaitingForGameSnackbar>(0);              
                builder.CloseComponent();
            };

            if (showWaitingForGame && _waitingSnackbar is null)
            {
                _waitingSnackbar = _snackbar.Add(content, Severity.Info, config =>
                {
                    config.RequireInteraction = true;
                    config.HideIcon = true;
                });
            }
            else if (_waitingSnackbar is not null)            
                _snackbar.Remove(_waitingSnackbar);            
        }
    }
}