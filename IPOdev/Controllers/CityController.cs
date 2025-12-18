using IPOdev.DAL.Context;
using Microsoft.AspNetCore.Mvc;

namespace IPOdev.Controllers
{
    public class CityController : Controller
    {
        EtiyopyaContext db = new EtiyopyaContext();
        public IActionResult Index()
        {
            var sehirler = db.Cities.ToList();
            return View(sehirler);
        }
    }
}
