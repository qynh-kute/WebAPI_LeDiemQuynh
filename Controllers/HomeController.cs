using Microsoft.AspNetCore.Mvc;

namespace WebMVC_SuaChua_HoTen_MaSinhVien.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
