using System.Web.Http;
using EcoRutas.Web.Api.Filtros;

namespace EcoRutas.Web.Api
{
    [ApiAuthorize(Roles = "Administrador")]
    [RoutePrefix("api/dashboard")]
    public class DashboardApiController : ApiBaseController
    {
        [HttpGet, Route("")]
        public IHttpActionResult Obtener()
        {
            return Ok(Servicios.Dashboard.ObtenerResumen());
        }
    }
}