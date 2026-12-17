using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using EcoRutas.Service.DTOs;
using EcoRutas.Service.Exceptions;
using EcoRutas.Web.Api.Filtros;
using EcoRutas.Web.Models;

namespace EcoRutas.Web.Api
{
    [ApiAuthorize(Roles = "Asociado")]
    [RoutePrefix("api/reservas")]
    public class ReservasApiController : ApiBaseController
    {
        [HttpPost, Route("")]
        public IHttpActionResult Reservar([FromBody] ConfirmarReservaViewModel modelo)
        {
            if (modelo?.Lineas == null || !modelo.Lineas.Any()
                || modelo.Lineas.Any(l => l?.Pasajeros == null || !l.Pasajeros.Any() || l.Pasajeros.Contains(null)))
                throw new ValidacionException("Debe indicar los pasajeros de cada salida.");

            List<ReservaLineaDto> lineas = modelo.Lineas.Select(l => new ReservaLineaDto
            {
                SalidaId = l.SalidaId,
                Pasajeros = l.Pasajeros
                    .Select(p => new PasajeroDto { Nombre = p.Nombre, Identificacion = p.Identificacion })
                    .ToList()
            }).ToList();

            var id = Servicios.Reservas.Reservar(UsuarioId, lineas);
            CarritoSesion.Vaciar(new HttpSessionStateWrapper(HttpContext.Current.Session));

            return Ok(new { id });
        }

        [HttpPut, Route("detalles/{detalleId:int}/cancelar")]
        public IHttpActionResult Cancelar(int detalleId)
        {
            Servicios.Reservas.CancelarDetalle(detalleId, UsuarioId);
            return Ok(new { mensaje = "Reserva cancelada." });
        }
    }
}