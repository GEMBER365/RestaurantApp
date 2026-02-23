using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;
using Android.Locations;

namespace RestaurantApp.Models
{
    public class OSMResults
    {
        [JsonIgnore]
        public string ShortName =>
            Address?.City ??
            Address?.Town ??
            Address?.Village ??
            DisplayName;

        [JsonPropertyName("display_name")]
        public string DisplayName { get; set; }

        [JsonPropertyName("lat")]
        public string Latitude { get; set; }

        [JsonPropertyName("lon")]
        public string Longitude { get; set; }

        [JsonPropertyName("address")]
        public OsmAddress Address { get; set; }
    }
    public class OsmAddress
    {
        [JsonPropertyName("city")]
        public string City { get; set; }

        [JsonPropertyName("town")]
        public string Town { get; set; }

        [JsonPropertyName("village")]
        public string Village { get; set; }
    }
}
