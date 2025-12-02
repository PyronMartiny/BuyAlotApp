using Buyalot.Data;
using BuyAlotApp.Models;
using Microsoft.Maui.ApplicationModel;

namespace BuyAlotApp.Views;

public partial class LoginPage : ContentPage
{
    private readonly Database _database;

    public LoginPage(Database database)
    {
        InitializeComponent();
        _database = database;
    }

    public LoginPage() : this((Database)MauiProgram.Services.GetService(typeof(Database))!) { }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(emailEntry.Text) || string.IsNullOrWhiteSpace(passwordEntry.Text))
        {
            await DisplayAlert("Error", "Email and password are required", "OK");
            return;
        }

        var user = await _database.AuthenticateUserAsync(emailEntry.Text, passwordEntry.Text); // Check login credentials
        if (user == null)
        {
            await DisplayAlert("Error", "Invalid email or password", "OK");
            return;
        }

        await Shell.Current.GoToAsync($"//main?email={user.Email}");
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//registration");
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
