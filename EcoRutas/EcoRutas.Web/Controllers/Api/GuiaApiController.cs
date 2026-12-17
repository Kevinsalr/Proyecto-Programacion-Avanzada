using System.Web.Http;
using EcoRutas.Service.DTOs;
using EcoRutas.Service.Exceptions;
using EcoRutas.Web.Api.Filtros;

namespace EcoRutas.Web.Api
{
    [ApiAuthorize(Roles = "Guia")]
    [RoutePrefix("api/guia")]
    public class GuiaApiController : ApiBaseController
    {
        [HttpPut, Route("salidas/{salidaId:int}/asistencia")]
        public IHttpActionResult Asistencia(int salidaId, [FromBody] AsistenciaDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.CodigoPase))
                throw new ValidacionException("Debe indicar el código del pase.");

            Servicios.Asistencia.Registrar(salidaId, UsuarioId, dto.CodigoPase, dto.Asistio);
            return Ok(new { mensaje = "Asistencia guardada." });
        }

        [HttpPost, Route("salidas/{salidaId:int}/cierre")]
        public IHttpActionResult Cerrar(int salidaId)
        {
            Servicios.Asistencia.CerrarLista(salidaId, UsuarioId);
            return Ok(new { mensaje = "Lista cerrada." });
        }
    }
}