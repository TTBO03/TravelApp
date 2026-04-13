namespace TravelApp.Services.Api;

public class ApiClientOptions
{
    // Default development base URL pointing to host machine on Hotspot network.
    // The port can be overridden by setting the environment variable TRAVELAPP_API_PORT
    // or by changing this value to the port your API uses.
    public string BaseUrl { get; set; } = "http://192.168.137.1:5293/";
}
