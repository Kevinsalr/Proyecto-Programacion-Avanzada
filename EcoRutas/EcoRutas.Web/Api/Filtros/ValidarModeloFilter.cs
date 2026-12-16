using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace EcoRutas.Web.Api.Filtros
{
    public class ValidarModeloFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(HttpActionContext context)
        {
            if (context.ModelState.IsValid) return;

            var errores = context.ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .ToList();

            var mensaje = errores.Any()
                ? string.Join(" ", errores)
                : "Los datos enviados no son válidos.";

            context.Response = context.Request.CreateResponse(
                HttpStatusCode.BadRequest, new { mensaje });
        }
    }
}