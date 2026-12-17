using System.Web.Http;
using EcoRutas.Web.Api.Filtros;
using Newtonsoft.Json.Serialization;

namespace EcoRutas.Web
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            config.MapHttpAttributeRoutes();

            config.Filters.Add(new ApiExceptionFilter());
            config.Filters.Add(new ValidarAntiForgeryApiFilter());
            config.Filters.Add(new ValidarModeloFilter());
            config.Filters.Add(new ApiAuthorizeAttribute());

            // La API responde solo JSON, en camelCase.
            config.Formatters.Remove(config.Formatters.XmlFormatter);
            config.Formatters.JsonFormatter.SerializerSettings.ContractResolver =
                new CamelCasePropertyNamesContractResolver();
        }
    }
}