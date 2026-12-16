using System.Data.Entity.Infrastructure;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Web.Http.Filters;
using EcoRutas.Service.Exceptions;

namespace EcoRutas.Web.Api.Filtros
{
    // Traduce las excepciones de negocio a códigos HTTP.
    public class ApiExceptionFilter : ExceptionFilterAttribute
    {
        public override void OnException(HttpActionExecutedContext context)
        {
            var ex = context.Exception;
            var codigo = HttpStatusCode.InternalServerError;
            var mensaje = "Ocurrió un error inesperado.";

            if (ex is ValidacionException)
            {
                codigo = HttpStatusCode.BadRequest;
                mensaje = ex.Message;
            }
            else if (ex is AccesoDenegadoException)
            {
                codigo = HttpStatusCode.Forbidden;
                mensaje = ex.Message;
            }
            else if (ex is NoEncontradoException)
            {
                codigo = HttpStatusCode.NotFound;
                mensaje = ex.Message;
            }
            else if (ex is ConflictoException)
            {
                codigo = HttpStatusCode.Conflict;
                mensaje = ex.Message;
            }
            else if (ex is DbUpdateConcurrencyException)
            {
                codigo = HttpStatusCode.Conflict;
                mensaje = "Otro usuario modificó estos datos. Recarga e intenta de nuevo.";
            }
            else
            {
                Trace.TraceError(ex.ToString());
            }

            context.Response = context.Request.CreateResponse(codigo, new { mensaje });
        }
    }
}