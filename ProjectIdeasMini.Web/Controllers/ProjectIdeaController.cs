using Microsoft.AspNetCore.Mvc;

namespace ProjectIdeasMini.Web.Controllers
{
    public class ProjectIdeasController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }
    }
}