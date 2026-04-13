using Microsoft.Extensions.DependencyInjection;
using TravelApp.Services.Abstractions;
using TravelApp.Services;

namespace TravelApp;

public partial class PoiDetailPage : ContentPage, IQueryAttributable
{
    private readonly IPoiApiClient _poiApiClient;

    public PoiDetailPage()
    {
        InitializeComponent();
        _poiApiClient = MauiProgram.Services.GetRequiredService<IPoiApiClient>();
    }

    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("poiId", out var poiIdObj) && int.TryParse(poiIdObj?.ToString(), out var poiId))
        {
            var poi = await _poiApiClient.GetByIdAsync(poiId, UserProfileService.PreferredLanguage);
            var titleLabel = this.FindByName<Label>("TitleLabel");
            var descLabel = this.FindByName<Label>("DescLabel");
            if (poi is not null)
            {
                if (titleLabel != null) titleLabel.Text = poi.Title;
                if (descLabel != null) descLabel.Text = poi.Description;
            }
            else
            {
                if (titleLabel != null) titleLabel.Text = "Không tìm thấy POI";
                if (descLabel != null) descLabel.Text = string.Empty;
            }
        }
    }
}
