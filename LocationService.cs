using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiAppLocation
{
    public static class LocationService
    {
        public static async Task<PermissionStatus> CheckAndRequestLocationPermissionAsync()
        {
            var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
            if (status == PermissionStatus.Granted)
                return status;

            status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            return status;
        }

        public static async Task<Location?> GetCurrentLocationAsync(CancellationToken cancellationToken = default)
        {
            var permission = await CheckAndRequestLocationPermissionAsync();
            if (permission != PermissionStatus.Granted)
                throw new Exception("Location permission not granted.");

            var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
            try
            {
                var location = await Geolocation.Default.GetLocationAsync(request, cancellationToken);
                return location;
            }
            catch (Exception ex)
            {
                // Hata yönetimi: servis kapalı, timeout, vs.
                System.Diagnostics.Debug.WriteLine($"Location error: {ex.Message}");
                return null;
            }
        }
    }
}
