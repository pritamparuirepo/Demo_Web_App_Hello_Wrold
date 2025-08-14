using Microsoft.AspNetCore.Mvc;

namespace Demo_Web_App_Hello_Wrold.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
