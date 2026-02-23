using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;
using RestaurantApp.Models;
using RestaurantApp.Services;
using static RestaurantApp.Models.OSMResults;

namespace RestaurantApp.ViewModels
{
    public class RestaurantViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;
        private readonly OSMService _osmService;

        public ObservableCollection<Restaurant> Restaurants { get; set; } = new();
        public ObservableCollection<OSMResults> AddressResults { get; set; } = new();
        public ObservableCollection<OSMResults> CityResults { get; set; } = new();

        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;

        private string _addressSearchText;
        public string AddressSearchText
        {
            get => _addressSearchText;
            set
            {
                if (_addressSearchText != value)
                {
                    _addressSearchText = value;
                    OnPropertyChanged();
                    
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        IsAddressDropdownVisible = true;
                        DebouncedSearch();
                    }
                    else
                    {
                        IsAddressDropdownVisible = false;
                        AddressResults.Clear();
                    }
                }
            }
        }

        private OSMResults _selectedAddress;
        public OSMResults SelectedAddress
        {
            get => _selectedAddress;
            set
            {
                if (_selectedAddress != value)
                {
                    _selectedAddress = value;
                    OnPropertyChanged();

                    if (value != null)
                    {
                        Address = value.DisplayName;
                        AddressSearchText = value.DisplayName;
                        AddressResults.Clear();
                        IsAddressDropdownVisible = false;
                        _selectedAddress = null;
                        OnPropertyChanged(nameof(SelectedAddress));
                    }
                }
            }
        }
        private string _citySearchText;
        public string CitySearchText
        {
            get => _citySearchText;
            set
            {
                if (_citySearchText != value)
                {
                    _citySearchText = value;
                    OnPropertyChanged();

                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        IsCityDropdownVisible = true;
                        DebouncedCitySearch();
                    }
                    else
                    {
                        IsCityDropdownVisible = false;
                        CityResults.Clear();
                    }
                }
            }
        }

        private OSMResults _selectedCity;
        public OSMResults SelectedCity
        {
            get => _selectedCity;
            set
            {
                if (_selectedCity != value)
                {
                    _selectedCity = value;
                    OnPropertyChanged();

                    if (value != null)
                    {
                        CitySearchText = value.ShortName; 
                        IsCityDropdownVisible = false;

                        CityResults.Clear();

                        _selectedCity = null;
                        OnPropertyChanged(nameof(SelectedCity));
                    }
                }
            }
        }

        private bool _isCityDropdownVisible = false;

        public bool IsCityDropdownVisible
        {
            get => _isCityDropdownVisible;
            set
            {
                if (_isCityDropdownVisible != value)
                {
                    _isCityDropdownVisible = value;
                    OnPropertyChanged();
                }
            }
        }
        private bool _isAddressDropdownVisible = false;

        public bool IsAddressDropdownVisible
        {
            get => _isAddressDropdownVisible;
            set
            {
                if (_isAddressDropdownVisible != value)
                {
                    _isAddressDropdownVisible = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }

        public RestaurantViewModel(DatabaseService _databaseService, OSMService osmService)
        {
            Title = "Restaurants";
            this._databaseService = _databaseService;
            this._osmService = osmService;
            AddCommand = new Command(async () => await AddRestaurant());
            UpdateCommand = new Command<Restaurant>(async (restaurant) => await UpdateRestaurant(restaurant));
            DeleteCommand = new Command<Restaurant>(async (restaurant) => await DeleteRestaurant(restaurant));

            LoadRestautants();
        }
        private async Task LoadRestautants()
        {
            var restaurants = await _databaseService.GetRestaurantsAsync();
            Restaurants.Clear();

            foreach (var restaurant in restaurants)
            {
                Restaurants.Add(restaurant);
            }
        }
        private async Task AddRestaurant()
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Address) || string.IsNullOrWhiteSpace(City))
                return;

            var restaurant = new Restaurant
            {
                Name = Name,
                Address = Address,
                City = City
            };
            await _databaseService.AddRestaurantAsync(restaurant);

            Name = Address = City = string.Empty;

            await LoadRestautants();
        }
        private async Task UpdateRestaurant(Restaurant restaurant)
        {
            await _databaseService.UpdateRestaurantAsync(restaurant);
            await LoadRestautants();
        }
        private async Task DeleteRestaurant(Restaurant restaurant)
        {
            await _databaseService.DeleteRestaurantAsync(restaurant);
            await LoadRestautants();
        }
        private CancellationTokenSource _cts;

        private async void DebouncedSearch()
        {
            _cts?.Cancel();
            _cts = new CancellationTokenSource();

            try
            {
                await Task.Delay(500, _cts.Token); // 500ms debounce

                var results = await _osmService.SearchAsync(AddressSearchText);

                AddressResults.Clear();
                foreach (var result in results)
                    AddressResults.Add(result);
            }
            catch (TaskCanceledException)
            {
                // Normaal bij snel typen
            }
        }

        private CancellationTokenSource _cityCts;

        private async void DebouncedCitySearch()
        {
            _cityCts?.Cancel();
            _cityCts = new CancellationTokenSource();

            try
            {
                await Task.Delay(500, _cityCts.Token);

                var results = await _osmService.SearchCitiesAsync(CitySearchText);

                CityResults.Clear();
                foreach (var result in results)
                    CityResults.Add(result);
            }
            catch (TaskCanceledException)
            {
                // normaal bij snel typen
            }
        }
    }
}
