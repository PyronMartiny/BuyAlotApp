using BuyAlotApp.Views;


namespace BuyAlotApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Register routes
        Routing.RegisterRoute("registration", typeof(RegistrationPage));
        Routing.RegisterRoute("login", typeof(LoginPage));
        Routing.RegisterRoute("main", typeof(MainPage));
        Routing.RegisterRoute("addproduct", typeof(AddProductPage));
        Routing.RegisterRoute("viewproducts", typeof(ViewProductsPage));
        Routing.RegisterRoute("viewcart", typeof(ViewCartPage));
    }
}
