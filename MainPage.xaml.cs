namespace MauiAppLocation
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void BtnGetAddress_Clicked(object sender, EventArgs e)
        {
            BtnGetAddress.IsEnabled = false;
            LblAddress.Text = "Konum alınıyor...";

            try
            {
                var loc = await LocationService.GetCurrentLocationAsync();
                if (loc == null)
                {
                    LblAddress.Text = "Konum alınamadı. Lütfen cihaz konum servislerini kontrol edin.";
                    return;
                }

                var address = await ReverseGeocodeService.GetAddressFromLocationAsync(loc);
                LblAddress.Text = address ?? $"Koordinatlar: {loc.Latitude:0.000000}, {loc.Longitude:0.000000}";
            }
            catch (PermissionException)
            {
                LblAddress.Text = "Konum izni reddedildi. Lütfen izin verin.";
            }
            catch (Exception ex)
            {
                LblAddress.Text = $"Hata: {ex.Message}";
            }
            finally
            {
                BtnGetAddress.IsEnabled = true;
            }
        }
    }
}
