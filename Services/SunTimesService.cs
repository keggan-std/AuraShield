#nullable enable
using System;
using Innovative.SolarCalculator;

namespace AuraShield.Services
{
    public class SunTimesResult
    {
        public TimeSpan Sunrise { get; set; }
        public TimeSpan Sunset { get; set; }
    }

    public class SunTimesService
    {
        public SunTimesResult CalculateSunTimes(double latitude, double longitude, DateTime date)
        {
            var solarTimes = new SolarTimes(date, latitude, longitude);

            return new SunTimesResult
            {
                Sunrise = solarTimes.Sunrise.TimeOfDay,
                Sunset = solarTimes.Sunset.TimeOfDay
            };
        }
    }
}
