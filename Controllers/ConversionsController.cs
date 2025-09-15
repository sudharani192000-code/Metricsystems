using Microsoft.AspNetCore.Mvc;
using Metricsystem.Models;

namespace Metricsystem.Controllers
{
    public class ConversionsController : Controller
    {
        [HttpGet]
        public IActionResult Fahrenheit()
        {
            return View(new TemperatureModel());
        }

        [HttpPost]
        public IActionResult Fahrenheit(TemperatureModel model, string submit)
        {
            if (submit == "Clear")
            {
                // Return a fresh model, no values
                ModelState.Clear();
                return View(new TemperatureModel());
            }

            if (ModelState.IsValid)
            {
                model.ConvertToCelsius();
                ViewBag.CelsiusConverted = model.CelsiusValue;
            }

            return View(model);
        }
    }
}
