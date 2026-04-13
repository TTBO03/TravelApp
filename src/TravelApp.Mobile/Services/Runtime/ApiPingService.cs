using System.Net.Http;
using System.Threading.Tasks;

namespace TravelApp.Services.Runtime;

public static class ApiPingService
{
    /// <summary>
    /// Ping the API health endpoint and return a user-friendly error message on failure.
    /// </summary>
    public static async Task<string?> PingAsync(string baseUrl, HttpClient? httpClient = null)
    {
        using var client = httpClient ?? new HttpClient();

        try
        {
            // Ensure baseUrl ends with '/'
            if (!baseUrl.EndsWith('/')) baseUrl += '/';

            var response = await client.GetAsync(new System.Uri(baseUrl + "health"));
            if (response.IsSuccessStatusCode)
            {
                return null; // null means OK
            }

            return $"API reachable but returned {(int)response.StatusCode} {response.ReasonPhrase}";
        }
        catch (HttpRequestException hre)
        {
            return $"HttpRequestException: {hre.Message}. Check that the API is running and the device can reach the host IP.";
        }
        catch (System.UriFormatException ufe)
        {
            return $"UriFormatException: {ufe.Message}. Verify the base URL format.";
        }
        catch (System.Exception ex)
        {
            return $"Unexpected error: {ex.Message}";
        }
    }
}
