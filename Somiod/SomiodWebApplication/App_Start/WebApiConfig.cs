using Newtonsoft.Json.Serialization;
using SomiodWebApplication.DBContext;
using SomiodWebApplication.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Web.Http;
using Unity;
using Unity.Lifetime;
using Unity.WebApi;

namespace SomiodWebApplication
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {

            // Web API configuration and services
            var container = new UnityContainer();

            // regista o DbContext
            container.RegisterType<SomiodContextBD>(
                new HierarchicalLifetimeManager());

            // regista o DiscoveryService
            container.RegisterType<IDiscoveryService, DiscoveryService>(
                new HierarchicalLifetimeManager());
            
            

            config.DependencyResolver = new UnityDependencyResolver(container);

            config.MapHttpAttributeRoutes();

        // Force JSON responses only (remove XML formatter)
        config.Formatters.Remove(config.Formatters.XmlFormatter);

            // Optional: make sure JSON uses camelCase or keep as-is (project uses specific names so be careful)
            // config.Formatters.JsonFormatter.SerializerSettings.ContractResolver = new Newtonsoft.Json.Serialization.DefaultContractResolver();

            // Register global filters (see JsonExceptionFilter below)
            var jsonFormatter = config.Formatters.JsonFormatter;

            jsonFormatter.SupportedMediaTypes.Clear();
            jsonFormatter.SupportedMediaTypes.Add(
                new MediaTypeHeaderValue("application/json")
            );

            // Newtonsoft.Json settings
            jsonFormatter.SerializerSettings.ContractResolver =
                new DefaultContractResolver();

            jsonFormatter.SerializerSettings.Formatting =
                Newtonsoft.Json.Formatting.Indented;

            // rotas


            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/somiod/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            config.Formatters.JsonFormatter.SupportedMediaTypes
                .Add(new MediaTypeHeaderValue("text/html"));
        }

    }
}
