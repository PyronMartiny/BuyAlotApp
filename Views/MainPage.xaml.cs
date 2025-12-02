using Buyalot.Data;
using BuyAlotApp.Models;

namespace BuyAlotApp.Views;

[QueryProperty(nameof(UserEmail), "email")] // Gets email from login page
public partial class MainPage : ContentPage
{
    private readonly Database _database;
    private User _user;

    public MainPage(Database database)
    {
        InitializeComponent();
        _database = database;
    }

    public MainPage() : this((Database)MauiProgram.Services.GetService(typeof(Database))!) { }

    public string UserEmail
    {
        set
        {
            LoadUser(value);
        }
    }

    private async void LoadUser(string email)
    {
        _user = await _database.GetUserByEmailAsync(email);
        if (_user != null)
            WelcomeLabel.Text = $"Welcome {_user.FirstName} {_user.LastName}";
    }

    private async void OnAddProductClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//addproduct");
    }

    private async void OnViewProductsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//viewproducts");
    }

    private async void OnViewCartClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//viewcart");
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//login"); // Prevents back navigation
    }
}