using GenshinWishAnalytic.Components.Dashboard;
using GenshinWishAnalytic.Components.SnackDialogs;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using MudBlazor.Charts;
using System;

namespace GenshinWishAnalytic.Components.Services
{
    public class NotificationService
    {

        private ISnackbar _snackbar;

        public NotificationService(ISnackbar snackbar)
        {
            _snackbar = snackbar;
            _snackbar.Configuration.SnackbarVariant = Variant.Outlined;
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
                config.ShowCloseIcon = false;            
            });

            return tcs.Task;
        }
    }
}
