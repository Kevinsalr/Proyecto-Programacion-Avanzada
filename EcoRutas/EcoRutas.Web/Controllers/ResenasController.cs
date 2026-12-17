using System.Web.Mvc;

namespace EcoRutas.Web.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ResenasController : BaseController
    {
        public ActionResult Index()
        {
            return View();
        }
    }
}