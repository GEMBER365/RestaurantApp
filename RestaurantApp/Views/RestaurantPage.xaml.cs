using RestaurantApp.ViewModels;

namespace RestaurantApp.Views;

public partial class RestaurantPage : ContentPage
{
	public RestaurantPage(RestaurantViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
    }
}