using System.Web.Mvc;

namespace EcoRutas.Web.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class DashboardController : BaseController
    {
        public ActionResult Index()
        {
            return View();
        }
    }
}