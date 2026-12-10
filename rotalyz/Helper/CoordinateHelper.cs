using System;
using System.Globalization;
using System.Windows.Forms;

namespace rotalyz.Helpers
{
    public static class CoordinateHelper
    {
        private const double EarthRadiusMeters = 6371000;

        public static bool TryParseCoordinates(
            string? coordinateText,
            out double latitude,
            out double longitude,
            out string errorMessage)
        {
            latitude = 0;
            longitude = 0;

            if (string.IsNullOrWhiteSpace(coordinateText))
            {
                errorMessage =
                    "Koordinat formatı hatalı!\n\n" +
                    "Doğru format: Enlem,Boylam\n" +
                    "Örnek: 40.8380,31.1620";
                return false;
            }

            string[] coordinates = coordinateText.Trim().Split(',');

            if (coordinates.Length != 2 ||
                !double.TryParse(
                    coordinates[0].Trim(),
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out latitude) ||
                !double.TryParse(
                    coordinates[1].Trim(),
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out longitude))
            {
                errorMessage =
                    "Koordinat formatı hatalı!\n\n" +
                    "Doğru format: Enlem,Boylam\n" +
                    "Örnek: 40.8380,31.1620";
                return false;
            }

            if (latitude < -90 || latitude > 90 ||
                longitude < -180 || longitude > 180)
            {
                errorMessage = "Enlem -90 ile 90, boylam -180 ile 180 arasında olmalıdır.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        public static bool TryParseOrShowWarning(
            string? coordinateText,
            out double latitude,
            out double longitude)
        {
            if (TryParseCoordinates(coordinateText, out latitude, out longitude, out string errorMessage))
            {
                return true;
            }

            MessageBox.Show(
                errorMessage,
                "Koordinat Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return false;
        }

        public static double CalculateDistance(
            double? userLatitude,
            double? userLongitude,
            double targetLatitude,
            double targetLongitude)
        {
            if (userLatitude == null || userLongitude == null)
                throw new ArgumentException("Kullanıcı koordinatları boş olamaz.");

            double lat1 = userLatitude.Value * Math.PI / 180;
            double lon1 = userLongitude.Value * Math.PI / 180;

            double lat2 = targetLatitude * Math.PI / 180;
            double lon2 = targetLongitude * Math.PI / 180;

            double deltaLat = lat2 - lat1;
            double deltaLon = lon2 - lon1;

            double a = Math.Pow(Math.Sin(deltaLat / 2), 2) +
                       Math.Cos(lat1) * Math.Cos(lat2) *
                       Math.Pow(Math.Sin(deltaLon / 2), 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return EarthRadiusMeters * c;
        }

        public static string FormatCoordinate(double latitude, double longitude)
        {
            return $"{latitude.ToString(CultureInfo.InvariantCulture)},{longitude.ToString(CultureInfo.InvariantCulture)}";
        }
    }
}
