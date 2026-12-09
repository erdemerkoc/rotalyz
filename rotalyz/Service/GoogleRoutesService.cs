
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

public class GoogleRoutesService
{
    private readonly string apiKey = "AIzaSyDc29G_z3QjS9V5H1o3GdWf6reZhuArpAY";

    private static readonly HttpClient client = new HttpClient();

    public async Task<(double MesafeKm, string Sure)> MesafeHesaplaAsync(
        double baslangicEnlem,
        double baslangicBoylam,
        double varisEnlem,
        double varisBoylam)
    {
        string url =
            "https://routes.googleapis.com/directions/v2:computeRoutes";

        var istek = new
        {
            origin = new
            {
                location = new
                {
                    latLng = new
                    {
                        latitude = baslangicEnlem,
                        longitude = baslangicBoylam
                    }
                }
            },
            destination = new
            {
                location = new
                {
                    latLng = new
                    {
                        latitude = varisEnlem,
                        longitude = varisBoylam
                    }
                }
            },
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

        double metre = route.GetProperty("distanceMeters").GetDouble();
        string sure = route.GetProperty("duration").GetString()!;


        return (metre / 1000.0, sure);
    }
}
