using RustiAdrianLab7.Models;
using Plugin.LocalNotification;
using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Devices.Sensors;
using System.Linq;

namespace RustiAdrianLab7
{
    public partial class ShopPage : ContentPage
    {
        public ShopPage()
        {
            InitializeComponent();
        }

        async void OnSaveButtonClicked(object sender, EventArgs e)
        {
            var shop = (Shop)BindingContext;
            await App.Database.SaveShopAsync(shop);
            await Navigation.PopAsync();
        }

        async void OnDeleteButtonClicked(object sender, EventArgs e)
        {
            var shop = (Shop)BindingContext;
            await App.Database.DeleteShopAsync(shop);
            await Navigation.PopAsync();
        }

        async void OnShowMapButtonClicked(object sender, EventArgs e)
        {
            try
            {
                var shop = (Shop)BindingContext;
                var address = shop.Adress;

                var locations = await Geocoding.GetLocationsAsync(address);
                var options = new MapLaunchOptions { Name = "Magazinul meu preferat" };
                var shopLocation = locations?.FirstOrDefault();

                if (shopLocation != null)
                {
                    await Microsoft.Maui.ApplicationModel.Map.OpenAsync(shopLocation, options);

                    // Verificăm distanța pentru notificare
                    var myLocation = await Geolocation.GetLocationAsync();
                    if (myLocation != null)
                    {
                        var distance = myLocation.CalculateDistance(shopLocation, DistanceUnits.Kilometers);

                        if (distance < 1) // 1 km
                        {
                            var request = new NotificationRequest
                            {
                                NotificationId = 100,
                                Title = "Ai de făcut cumpărături în apropiere!",
                                Description = shop.ShopName + " - " + address,
                                Schedule = new NotificationRequestSchedule
                                {
                                    NotifyTime = DateTime.Now.AddSeconds(1)
                                }
                            };

                            await LocalNotificationCenter.Current.Show(request);
                        }
                    }
                }
                else
                {
                    await DisplayAlert("Eroare", "Adresa nu a putut fi găsită pe hartă", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Eroare", ex.Message, "OK");
            }
        }
    }
}