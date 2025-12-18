using IPOdev.DAL.Context;
using Microsoft.AspNetCore.Mvc;

namespace IPOdev.Controllers
{
    public class PlacesController : Controller
    {
        EtiyopyaContext db = new EtiyopyaContext();
        public IActionResult Index()
        {
            var onemliYerler = db.Places.ToList();
            return View(onemliYerler);
        }
    }
}
