
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using rotalyz.Data;

public class GoogleRoutesService
{
    private static readonly HttpClient client = new HttpClient
    {
        Timeout = TimeSpan.FromSeconds(10)
    };

    public async Task<(double MesafeKm, string Sure)> MesafeHesaplaAsync(
        double baslangicEnlem,
        double baslangicBoylam,
        double varisEnlem,
        double varisBoylam)
    {
        string apiKey = DbConnection.GetGoogleRoutesApiKey();
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException(
                "Google Routes API anahtarı yapılandırılmamış. Lütfen 'appsettings.Local.json' dosyasındaki 'GoogleRoutes:ApiKey' alanını doldurun.");
        }

        string url =
            "https://routes.googleapis.com/directions/v2:computeRoutes";

        var istek = new
        {
            origin = CreateWaypoint(baslangicEnlem, baslangicBoylam),
            destination = CreateWaypoint(varisEnlem, varisBoylam),
            travelMode = "DRIVE",
            languageCode = "tr-TR",
            units = "METRIC"
        };

        string json = JsonSerializer.Serialize(istek);

        using var request = new HttpRequestMessage(
            HttpMethod.Post, url);

        request.Headers.Add("X-Goog-Api-Key", apiKey);
        request.Headers.Add(
            "X-Goog-FieldMask",
            "routes.distanceMeters,routes.duration");

        request.Content = new StringContent(
            json, Encoding.UTF8, "application/json");

        using var response = await client.SendAsync(request);

        string cevap = await response.Content.ReadAsStringAsync();

        response.EnsureSuccessStatusCode();

        using JsonDocument document = JsonDocument.Parse(cevap);

        JsonElement routes = document.RootElement
            .GetProperty("routes");

        if (routes.GetArrayLength() == 0)
            throw new Exception("Bu koordinatlar için rota bulunamadı.");

        JsonElement route = routes[0];

        double metre = route.TryGetProperty("distanceMeters", out JsonElement distanceElement)
            ? distanceElement.GetDouble()
            : 0.0;
        string sure = route.TryGetProperty("duration", out JsonElement durationElement)
            ? durationElement.GetString() ?? "0s"
            : "0s";

        return (metre / 1000.0, sure);
    }

    private static object CreateWaypoint(double latitude, double longitude)
    {
        return new
        {
            location = new
            {
                latLng = new
                {
                    latitude,
                    longitude
                }
            }
        };
    }
}
