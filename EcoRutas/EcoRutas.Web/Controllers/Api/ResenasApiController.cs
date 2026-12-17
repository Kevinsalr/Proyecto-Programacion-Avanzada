using System.Web.Http;
using EcoRutas.Service.DTOs;
using EcoRutas.Web.Api.Filtros;

namespace EcoRutas.Web.Api
{
    [ApiAuthorize(Roles = "Administrador")]
    [RoutePrefix("api/resenas")]
    public class ResenasApiController : ApiBaseController
    {
        [HttpGet, Route("pendientes")]
        public IHttpActionResult Pendientes()
        {
            return Ok(Servicios.Resenas.ListarPendientes());
        }

        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Moderar(int id, [FromBody] ModerarResenaDto dto)
        {
            Servicios.Resenas.Moderar(id, dto?.Estado);
            return Ok(new { mensaje = "Reseña actualizada." });
        }
    }
}