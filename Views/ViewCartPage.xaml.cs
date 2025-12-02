using Buyalot.Data;
using BuyAlotApp.Models;
using System.Globalization;
using System.Linq;

namespace BuyAlotApp.Views;

public partial class ViewCartPage : ContentPage
{
    private readonly Database _database;

    public ViewCartPage(Database database)
    {
        InitializeComponent();
        _database = database;
    }

    public ViewCartPage() : this((Database)MauiProgram.Services.GetService(typeof(Database))!) { }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadCartItemsAsync();
    }

    private async Task LoadCartItemsAsync()
    {
        var items = await _database.GetCartItemsAsync();
        cartCollectionView.ItemsSource = items;
        UpdateCartTotal(items); // Calculate and display total
    }

    private void UpdateCartTotal(List<CartItem> items)
    {
        decimal total = items.Sum(item => item.Price);
        cartTotalLabel.Text = $"Total: {total.ToString("C", new CultureInfo("en-ZA"))}"; // ZAR currency format
    }

    private async void OnRemoveClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is CartItem item)
        {
            await _database.RemoveFromCartAsync(item);
            await DisplayAlert("Removed", $"{item.ProductName} has been removed from the cart", "OK");
            await LoadCartItemsAsync(); // Refresh list and total
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//main");
    }
}
