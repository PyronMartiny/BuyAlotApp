using BuyAlotApp.Models;
using Buyalot.Data;
using System.Collections.ObjectModel;

namespace BuyAlotApp.Views;

public partial class ViewProductsPage : ContentPage
{
    private readonly Database _database;
    public ObservableCollection<Product> Products { get; set; } = new ObservableCollection<Product>();

    public ViewProductsPage(Database database)
    {
        InitializeComponent();
        _database = database;
        BindingContext = this;
    }

    public ViewProductsPage() : this((Database)MauiProgram.Services.GetService(typeof(Database))!) { }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadProductsAsync();
    }

    private async Task LoadProductsAsync()
    {
        Products.Clear();
        var products = await _database.GetProductsAsync();
        foreach (var product in products)
        {
            Products.Add(product);
        }
    }

    private async void OnAddToCartClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is Product product)
        {
            var cartItem = new CartItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Price = product.Price,
                Quantity = 1
            };

            await _database.AddToCartAsync(cartItem);
            await DisplayAlert("Success", $"{product.Name} added to cart", "OK");
        }
    }

    private async void OnRemoveProductClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is Product product)
        {
            bool confirm = await DisplayAlert("Confirm", $"Are you sure you want to remove {product.Name}?", "Yes", "No");
            if (confirm)
            {
                await _database.DeleteProductAsync(product);
                await DisplayAlert("Removed", $"{product.Name} has been removed from the database", "OK");
                await LoadProductsAsync(); // Refresh list
            }
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//main");
    }
}
