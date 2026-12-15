using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;


namespace zegar
{
    internal class niewiem // klasa jest widoczna na całym projekcie 
    {
        [JsonPropertyName("current")] // atrybut mapujący. Gdy w JSON-ie zobaczysz klucz "current" 
        public CurrentWeather Current {  get; set; } // "Current" nazwa właściwości w kodzie c#
        [JsonPropertyName("current_units")] //  robi dokładnie to samo dla sekcji "current_units" API przesyła jednostki ("°C", "km/h").
        public Current_Units CurrentUnits { get; set; }
    }
    internal class CurrentWeather
    {
        [JsonPropertyName("time")]
        public string Time { get; set; }
        [JsonPropertyName("temperature_2m")]
        public double Temp {  get; set; }
        [JsonPropertyName("wind_speed_10m")]
        public double WindSpeed {  get; set; }
        [JsonPropertyName("weather_core")]
        public int WeatherCode { get; set; }
    }
    internal class Current_Units
    {
        [JsonPropertyName("temperature_2m")]
        public string Temp {  get; set; }
        [JsonPropertyName("wind_speed_10m")]
        public string WindSpeed { get; set; }
    }
}
