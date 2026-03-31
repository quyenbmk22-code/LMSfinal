using Microsoft.AspNetCore.Mvc;

namespace LMSfinal.Areas.Admin.Controllers
{
    public class CourseController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
