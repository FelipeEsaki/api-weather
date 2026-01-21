namespace Weather.Api.Exceptions
{
    public class WeatherNotFoundException: Exception
    {
        public WeatherNotFoundException(string message): base(message)
        {
            
        }
    }

    public class ExternalWeatherServiceException: Exception
    {
        public ExternalWeatherServiceException(string message): base(message)
        {
            
        }
    }
}
