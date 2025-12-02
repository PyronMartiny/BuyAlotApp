using Buyalot.Data;
using BuyAlotApp.Models;
using Microsoft.Maui.ApplicationModel;

namespace BuyAlotApp.Views;

public partial class AddProductPage : ContentPage
{
    private readonly Database _database;

    public AddProductPage(Database database)
    {
        InitializeComponent();
        _database = database;
    }

    public AddProductPage() : this((Database)MauiProgram.Services.GetService(typeof(Database))!) { }

    private async void OnAddProductClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(productIdEntry.Text) ||
            string.IsNullOrWhiteSpace(nameEntry.Text) ||
            string.IsNullOrWhiteSpace(typeEntry.Text) ||
            string.IsNullOrWhiteSpace(priceEntry.Text))
        {
            await DisplayAlert("Error", "All fields are required", "OK");
            return;
        }

        if (!decimal.TryParse(priceEntry.Text, out decimal price)) // Validate price is number
        {
            await DisplayAlert("Error", "Price must be a valid number", "OK");
            return;
        }

        var product = new Product
        {
            ProductId = productIdEntry.Text,
            Name = nameEntry.Text,
            Type = typeEntry.Text,
            Price = price
        };

        await _database.AddProductAsync(product); // Save to database

        await DisplayAlert("Success", "Product added", "OK");

        productIdEntry.Text = string.Empty;
        nameEntry.Text = string.Empty;
        typeEntry.Text = string.Empty;
        priceEntry.Text = string.Empty;
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//main");
    }

    private void OnEntryHandlerChanged(object sender, EventArgs e)
    {
        if (sender is Entry entry)
        {
#if ANDROID
            var handler = entry.Handler;
            if (handler?.PlatformView is Android.Widget.EditText editText)
            {
                editText.Focusable = true;
                editText.FocusableInTouchMode = true;
                editText.FocusChange += (s, args) =>
                {
                    if (args.HasFocus)
                    {
                        var imm = (Android.Views.InputMethods.InputMethodManager)Platform.CurrentActivity?.GetSystemService(Android.Content.Context.InputMethodService);
                        imm?.ShowSoftInput(editText, Android.Views.InputMethods.ShowFlags.Implicit);
                    }
                };
            }
#endif
        }
    }
}