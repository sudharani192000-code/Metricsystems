using Microsoft.AspNetCore.Mvc;
using Metricsystem.Models;

namespace Metricsystem.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(TemperatureModel model)
        {
            if (ModelState.IsValid)
            {
                model.ConvertToCelsius();
                ViewBag.CelsiusConverted = model.CelsiusValue;
            }
            return View(model);
        }
    }
}
