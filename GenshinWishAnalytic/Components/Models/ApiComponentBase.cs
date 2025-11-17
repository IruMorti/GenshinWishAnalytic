using Microsoft.AspNetCore.Components;

namespace GenshinWishAnalytic.Components.Models
{
    public class ApiComponentBase : ComponentBase, IDisposable
    {
        [Inject] public required ApiDataContext ApiDataContext { get; set; }

        protected override void OnInitialized() => ApiDataContext.StateChanged += OnStateChanged;

        private void OnStateChanged(object? sender, EventArgs e)
            => InvokeAsync(StateHasChanged);

        public void Dispose() => ApiDataContext.StateChanged -= OnStateChanged;
    }
}
