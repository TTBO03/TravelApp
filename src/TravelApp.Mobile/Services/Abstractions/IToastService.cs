namespace TravelApp.Services.Abstractions;

public interface IToastService
{
    ValueTask ShowAsync(string message, int durationMs = 2000);
}
