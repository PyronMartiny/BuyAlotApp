using Buyalot.Data;
using BuyAlotApp.Models;
using Microsoft.Maui.ApplicationModel;

namespace BuyAlotApp.Views;

public partial class RegistrationPage : ContentPage
{
    private readonly Database _database;

    public RegistrationPage(Database database)
    {
        InitializeComponent();
        _database = database;
    }

    public RegistrationPage() : this((Database)MauiProgram.Services.GetService(typeof(Database))!) { }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(firstNameEntry.Text) ||
            string.IsNullOrWhiteSpace(lastNameEntry.Text) ||
            string.IsNullOrWhiteSpace(emailEntry.Text) ||
            string.IsNullOrWhiteSpace(passwordEntry.Text) ||
            string.IsNullOrWhiteSpace(mobileEntry.Text) ||
            string.IsNullOrWhiteSpace(addressEntry.Text))
        {
            await DisplayAlert("Error", "All fields are required", "OK");
            return;
        }

        if (passwordEntry.Text?.Length < 6)
        {
            await DisplayAlert("Error", "Password must be at least 6 characters", "OK");
            return;
        }

        if (!System.Text.RegularExpressions.Regex.IsMatch(emailEntry.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) // Validate email format
        {
            await DisplayAlert("Error", "Invalid email format", "OK");
            return;
        }

        if (!System.Text.RegularExpressions.Regex.IsMatch(mobileEntry.Text, @"^\d+$"))
        {
            await DisplayAlert("Error", "Mobile number must contain only numbers", "OK");
            return;
        }

        var existingUser = await _database.GetUserByEmailAsync(emailEntry.Text); // Check if email exists
        if (existingUser != null)
        {
            await DisplayAlert("Error", "Email already registered", "OK");
            return;
        }

        var user = new User
        {
            FirstName = firstNameEntry.Text!,
            LastName = lastNameEntry.Text!,
            Email = emailEntry.Text!,
            Password = passwordEntry.Text!,
            MobileNumber = mobileEntry.Text!,
            Address = addressEntry.Text!
        };

        await _database.AddUserAsync(user); // Save user to database

        await DisplayAlert("Success", "Registration successful", "OK");

        await Shell.Current.GoToAsync("//login");
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//login");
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