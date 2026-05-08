using Microsoft.AspNetCore.Mvc;

namespace CrudTaskretry.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
