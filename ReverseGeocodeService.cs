using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
    using Microsoft.Maui.Devices.Sensors;

namespace MauiAppLocation
{

    public static class ReverseGeocodeService
    {
        public static async Task<string?> GetAddressFromLocationAsync(Location location)
        {
            if (location == null)
                return null;

            try
            {
                var placemarks = await Geocoding.Default.GetPlacemarksAsync(location);
                var placemark = placemarks?.FirstOrDefault();
                if (placemark == null)
                    return null;

                // Örnek: sokak + mahalle + şehir + ülke
                var parts = new[]
            {
                placemark.Thoroughfare,      // sokak adı
                placemark.SubThoroughfare,   // bina no
                placemark.SubLocality,       // semt/mahalle
                placemark.Locality,          // şehir
                placemark.AdminArea,         // eyalet/il
                placemark.PostalCode,
                placemark.CountryName
            }
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .ToArray();

                return parts.Length > 0 ? string.Join(", ", parts) : placemark.FeatureName ?? null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Reverse geocode error: {ex.Message}");
                return null;
            }
        }
    }

}
