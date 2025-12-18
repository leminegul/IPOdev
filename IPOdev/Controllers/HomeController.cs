using System.Diagnostics;
using IPOdev.DAL.Context;
using IPOdev.Models;
using Microsoft.AspNetCore.Mvc;

namespace IPOdev.Controllers
{
    public class HomeController : Controller
    {
        EtiyopyaContext db = new EtiyopyaContext();
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            ViewBag.name = db.Countries.Select(x => x.Name).FirstOrDefault();
            ViewBag.capital = db.Countries.Select(x => x.Capital).FirstOrDefault();
            ViewBag.location = db.Countries.Select(x => x.Location).FirstOrDefault();
            ViewBag.population = db.Countries.Select(x => x.Population).FirstOrDefault();
            ViewBag.officallanguage = db.Countries.Select(x => x.OfficialLanguage).FirstOrDefault();
            ViewBag.LocalLanguage = db.Countries.Select(x => x.LocalLanguages).FirstOrDefault();
            ViewBag.Cliamte = db.Countries.Select(x => x.Climate).FirstOrDefault();
            ViewBag.Desciption = db.Countries.Select(x => x.Description).FirstOrDefault();
            var slider = db.Sliders.ToList();
            return View(slider);
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

    }
}
