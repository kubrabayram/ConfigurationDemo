namespace WebDemo
{
    public class WeatherForecast
    {
        public WeatherForecast(string city, DateOnly date, int temperatureC, string summary)
        {
            City = city;
            Date = date;
            TemperatureC = temperatureC;
            Summary = summary;
        }

        public DateOnly Date { get; set; }

        public int TemperatureC { get; set; }

        public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);

        public string Summary { get; set; }

        public string City { get; set; }
    }
}
