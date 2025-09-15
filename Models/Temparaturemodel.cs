using System.ComponentModel.DataAnnotations;

namespace Metricsystem.Models
{
    public class TemperatureModel
    {
        [Required(ErrorMessage = "Please enter a Fahrenheit value.")]
        [Range(-200, 2000, ErrorMessage = "Value must be between -200 and 2000.")]
        public double? FahrenheitValue { get; set; }

        public double? CelsiusValue { get; set; }

        public void ConvertToCelsius()
        {
            if (FahrenheitValue.HasValue)
            {
                CelsiusValue = (FahrenheitValue.Value - 32.0) * 5.0 / 9.0;
            }
        }
    }
}
