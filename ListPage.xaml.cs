using RustiAdrianLab7.Models;
using System.Linq;

namespace RustiAdrianLab7
{
    public partial class ListPage : ContentPage
    {
        public ListPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Umple Picker-ul cu magazinele din baza de date
            var shops = await App.Database.GetShopsAsync();
            ShopPicker.ItemsSource = shops;
            ShopPicker.ItemDisplayBinding = new Binding("ShopDetails");

            var shopl = (ShopList)BindingContext;
            listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);

            // Selectează magazinul corect dacă lista are deja un magazin asignat
            if (shopl.ShopID != 0)
            {
                foreach (Shop s in shops)
                {
                    if (s.ID == shopl.ShopID)
                    {
                        ShopPicker.SelectedItem = s;
                        break;
                    }
                }
            }
        }

        async void OnSaveButtonClicked(object sender, EventArgs e)
        {
            var slist = (ShopList)BindingContext;

            // Salvează ID-ul magazinului selectat
            if (ShopPicker.SelectedItem != null)
            {
                var selectedShop = (Shop)ShopPicker.SelectedItem;
                slist.ShopID = selectedShop.ID;
            }

            slist.Date = DateTime.UtcNow;
            await App.Database.SaveShopListAsync(slist);
            await Navigation.PopAsync();
        }

        async void OnDeleteButtonClicked(object sender, EventArgs e)
        {
            var slist = (ShopList)BindingContext;
            await App.Database.DeleteShopListAsync(slist);
            await Navigation.PopAsync();
        }

        async void OnChooseButtonClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ProductPage((ShopList)this.BindingContext)
            {
                BindingContext = new Product()
            });
        }

        async void OnDeleteItemButtonClicked(object sender, EventArgs e)
        {
            if (listView.SelectedItem != null)
            {
                var selectedProduct = listView.SelectedItem as Product;
                var shopList = (ShopList)BindingContext;

                // Ștergem direct din ListProduct
                await App.Database.ExecuteAsync(
                    "DELETE FROM ListProduct WHERE ShopListID = ? AND ProductID = ?",
                    shopList.ID, selectedProduct.ID);

                // Reîmprospătăm lista
                listView.ItemsSource = await App.Database.GetListProductsAsync(shopList.ID);
            }
            else
            {
                await DisplayAlert("Selectare", "Te rog selectează un produs din listă pentru a-l șterge", "OK");
            }
        }
    }
}