using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Helpers;
using System.Web.Http.Controllers;
using System.Web.Mvc;

namespace EcoRutas.Web.Api.Filtros
{
    public class ValidarAntiForgeryApiFilter : System.Web.Http.Filters.ActionFilterAttribute
    {
        public override void OnActionExecuting(HttpActionContext context)
        {
            if (context.Request.Method == HttpMethod.Get) return;

            try
            {
                var cookie = HttpContext.Current.Request.Cookies[AntiForgeryConfig.CookieName];

                var token = context.Request.Headers.Contains("RequestVerificationToken")
                    ? context.Request.Headers.GetValues("RequestVerificationToken").FirstOrDefault()
                    : null;

                AntiForgery.Validate(cookie?.Value, token);
            }
            catch (HttpAntiForgeryException)
            {
                context.Response = context.Request.CreateResponse(
                    HttpStatusCode.BadRequest,
                    new { mensaje = "El token de seguridad no es válido. Recarga la página." });
            }
        }
    }
}