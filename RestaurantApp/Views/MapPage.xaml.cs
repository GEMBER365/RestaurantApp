using RestaurantApp.ViewModels;

namespace RestaurantApp.Views;

public partial class MapPage : ContentPage
{
	public MapPage(MapViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;

        string html = @"
        <!DOCTYPE html>
        <html>
        <head>
            <meta name='viewport' content='width=device-width, initial-scale=1.0'>
            <link rel='stylesheet' href='https://unpkg.com/leaflet/dist/leaflet.css' />
            <script src='https://unpkg.com/leaflet/dist/leaflet.js'></script>
            <style>
                html, body { margin: 0; padding: 0; height: 100%; }
                #map { width: 100%; height: 100%; }
            </style>
        </head>
        <body>
            <div id='map'></div>
            <script>
                var map = L.map('map').setView([51.2194, 4.4025], 13);

                L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
                    attribution: '© OpenStreetMap contributors'
                }).addTo(map);

                L.marker([51.2194, 4.4025]).addTo(map)
                    .bindPopup('Antwerpen')
                    .openPopup();
            </script>
        </body>
        </html>";

        MapWebView.Source = new HtmlWebViewSource
        {
            Html = html
        };
    }
}