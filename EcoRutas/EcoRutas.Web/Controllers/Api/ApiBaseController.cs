using System.Web;
using System.Web.Http;
using EcoRutas.Data.Context;
using EcoRutas.Service.Implementaciones;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;

namespace EcoRutas.Web.Api
{
    public abstract class ApiBaseController : ApiController
    {
        private ServiceFactory _servicios;

        protected ServiceFactory Servicios
        {
            get
            {
                if (_servicios == null)
                {
                    var owin = HttpContext.Current.GetOwinContext();
                    var contexto = owin.Get<EcoRutasContext>();
                    var userManager = owin.GetUserManager<ApplicationUserManager>();
                    _servicios = new ServiceFactory(contexto, userManager);
                }
                return _servicios;
            }
        }

        protected string UsuarioId
        {
            get { return User.Identity.GetUserId(); }
        }
    }
}