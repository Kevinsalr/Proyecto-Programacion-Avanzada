using System.Linq;
using System.Web;
using System.Web.Http;
using EcoRutas.Service.Exceptions;
using EcoRutas.Web.Api.Filtros;
using EcoRutas.Web.Models;

namespace EcoRutas.Web.Api
{
    [ApiAuthorize(Roles = "Asociado")]
    [RoutePrefix("api/carrito")]
    public class CarritoApiController : ApiBaseController
    {
        [HttpPost, Route("")]
        public IHttpActionResult Agregar([FromBody] AgregarCarritoModel modelo)
        {
            if (modelo == null || modelo.Cantidad < 1 || modelo.Cantidad > 6)
                throw new ValidacionException("La cantidad debe estar entre 1 y 6 pasajeros.");

            var salida = Servicios.Catalogo
                .ObtenerSalidasParaCarrito(new[] { modelo.SalidaId })
                .FirstOrDefault();

            if (salida == null)
                throw new NoEncontradoException("La salida no existe.");

            if (!salida.Disponible)
                throw new ConflictoException("La salida ya no está disponible.");

            if (modelo.Cantidad > salida.CuposDisponibles)
                throw new ConflictoException("Solo quedan " + salida.CuposDisponibles + " cupos.");

            var sesion = new HttpSessionStateWrapper(HttpContext.Current.Session);
            var carrito = CarritoSesion.Obtener(sesion);
            var item = carrito.FirstOrDefault(i => i.SalidaId == modelo.SalidaId);

            if (item == null)
                carrito.Add(new CarritoItem { SalidaId = modelo.SalidaId, CantidadPasajeros = modelo.Cantidad });
            else
                item.CantidadPasajeros = modelo.Cantidad;

            return Ok(new { enCarrito = carrito.Count });
        }
    }
}