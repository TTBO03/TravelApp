using TravelApp.Services.Abstractions;

namespace TravelApp.Services.Platforms.Android;

public class AndroidToastService : IToastService
{
    public ValueTask ShowAsync(string message, int durationMs = 2000)
    {
        var length = global::Android.Widget.ToastLength.Short;
        if (durationMs > 3500) length = global::Android.Widget.ToastLength.Long;

        global::Android.Widget.Toast.MakeText(global::Android.App.Application.Context, message, length).Show();
        return ValueTask.CompletedTask;
    }
}
