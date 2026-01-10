namespace GorselOdev3.Models;

public class WeatherResponse
{
    public List<CurrentCondition> current_condition { get; set; }
}

public class CurrentCondition
{
    public string temp_C { get; set; }
    public List<WeatherDesc> weatherDesc { get; set; }
    public List<WeatherIcon> weatherIconUrl { get; set; }
}

public class WeatherDesc
{
    public string value { get; set; }
}

public class WeatherIcon
{
    public string value { get; set; }
}
