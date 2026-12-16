using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;

namespace EcoRutas.Web.Api.Filtros
{
    // 401 si no hay sesión, 403 si el rol no tiene permiso.
    public class ApiAuthorizeAttribute : AuthorizeAttribute
    {
        protected override void HandleUnauthorizedRequest(HttpActionContext context)
        {
            var usuario = context.RequestContext.Principal;
            var autenticado = usuario != null && usuario.Identity.IsAuthenticated;

            context.Response = context.Request.CreateResponse(
                autenticado ? HttpStatusCode.Forbidden : HttpStatusCode.Unauthorized,
                new
                {
                    mensaje = autenticado
                        ? "No tienes permiso para realizar esta acción."
                        : "Tu sesión expiró. Inicia sesión nuevamente."
                });
        }
    }
}