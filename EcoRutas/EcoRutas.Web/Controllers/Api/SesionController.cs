using System.Web.Http;
using EcoRutas.Web.Api.Filtros;

namespace EcoRutas.Web.Api
{
    [ApiAuthorize]
    [RoutePrefix("api/sesion")]
    public class SesionController : ApiBaseController
    {
        [HttpGet, Route("")]
        public IHttpActionResult Obtener()
        {
            return Ok(new { usuario = User.Identity.Name });
        }

        [HttpGet, Route("admin")]
        [ApiAuthorize(Roles = "Administrador")]
        public IHttpActionResult SoloAdmin()
        {
            return Ok(new { mensaje = "Eres administrador." });
        }
    }
}