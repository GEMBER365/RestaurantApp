using RestaurantApp.ViewModels;

namespace RestaurantApp.Views;

    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage(BaseViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }
    }