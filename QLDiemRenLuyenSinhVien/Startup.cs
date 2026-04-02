using Microsoft.AspNetCore.Mvc;

namespace QLDiemRenLuyenSinhVien.Web
{
    public class Startup : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
