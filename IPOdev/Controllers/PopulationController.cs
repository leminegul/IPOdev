using IPOdev.DAL.Context;
using Microsoft.AspNetCore.Mvc;

namespace IPOdev.Controllers
{
    public class PopulationController : Controller
    {
        EtiyopyaContext db = new EtiyopyaContext();
        public IActionResult Index()
        {
            var values = db.Populations.ToList();
            return View(values);
        }
    }
}
