using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace WebApiPoliMusicRestXMLV4
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Configuración y servicios de Web API

            // Servicio REST + XML: se usa XmlSerializer para que el XML generado sea
            // limpio (sin el espacio de nombres de DataContract) y se quita el formateador
            // JSON para que el servicio responda siempre en XML, incluso desde el navegador.
            config.Formatters.XmlFormatter.UseXmlSerializer = true;
            config.Formatters.Remove(config.Formatters.JsonFormatter);

            // Rutas de Web API
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}
