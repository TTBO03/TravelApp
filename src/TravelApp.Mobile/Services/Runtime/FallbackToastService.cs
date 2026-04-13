using System.Threading.Tasks;
using TravelApp.Services.Abstractions;

namespace TravelApp.Services.Runtime;

public class FallbackToastService : IToastService
{
    public async ValueTask ShowAsync(string message, int durationMs = 2000)
    {
        // Fallback uses DisplayAlert on main thread
        await Microsoft.Maui.ApplicationModel.MainThread.InvokeOnMainThreadAsync(async () =>
        {
            var page = Application.Current?.MainPage;
            if (page != null)
            {
                await page.DisplayAlert(string.Empty, message, "OK");
            }
        });
    }
}
