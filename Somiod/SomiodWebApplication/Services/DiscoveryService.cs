using SomiodWebApplication.DBContext;
using SomiodWebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Data.Entity; // <-- Add this to enable the lambda overload of Include

namespace SomiodWebApplication.Services
{
    public class DiscoveryService : IDiscoveryService
    {
        private readonly SomiodContextBD db;

        public DiscoveryService(SomiodContextBD context)
        {
            db = context;
        }

        /// <summary>
        /// Handles discovery requests for root-level resources based on the specified discovery type.
        /// </summary>
        /// <remarks>This method is typically used to enumerate top-level resources in the system for the
        /// specified type.  The response content type is always <c>application/json</c>.</remarks>
        /// <param name="request">The HTTP request message to which the response will be associated.</param>
        /// <param name="discoveryType">The type of resource to discover at the root level.  Supported values are <c>"application"</c>,
        /// <c>"container"</c>, <c>"content-instance"</c>, and <c>"subscription"</c>.  The comparison is
        /// case-insensitive.</param>
        /// <returns>An <see cref="HttpResponseMessage"/> containing the discovered resources in JSON format with a status code
        /// of 200 (OK)  if the <paramref name="discoveryType"/> is valid; otherwise, a response with status code 400
        /// (Bad Request) and an error message.</returns>
        public HttpResponseMessage DiscoverRoot(
            HttpRequestMessage request,
            string discoveryType
            )
        {
            switch (discoveryType.ToLowerInvariant())
            {
                case "application":
                    return request.CreateResponse(
                        HttpStatusCode.OK,
                        DiscoverApplications(), 
                        "application/json");
                case "container":
                    return request.CreateResponse(
                        HttpStatusCode.OK,
                        DiscoverContainers(),
                        "application/json");

                case "content-instance":
                    return request.CreateResponse(
                        HttpStatusCode.OK,
                        DiscoverContentInstances(),
                        "application/json");
                case "subscription":
                    return request.CreateResponse(
                        HttpStatusCode.OK,
                        DiscoverSubscriptions(),
                        "application/json");
                default:
                    return request.CreateResponse(HttpStatusCode.BadRequest,
                        new { error = "Invalid somiod-discovery resource type" });
            }
        }

        /// <summary>
        /// Discover resources from an application level based on the specified discovery type.
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="discoveryType"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public HttpResponseMessage DiscoverFromApplication(
     string appId,
     string discoveryType,
     HttpRequestMessage request)
        {
            switch (discoveryType.ToLowerInvariant())
            {
                case "application":
                    return Empty(request);

                case "container":
                    return request.CreateResponse(
                        HttpStatusCode.OK,
                        DiscoverContainers(appId),
                        "application/json");

                case "content-instance":
                    return request.CreateResponse(
                        HttpStatusCode.OK,
                        DiscoverContentInstances(appId),
                        "application/json");
                case "subscription":
                    return request.CreateResponse(
                        HttpStatusCode.OK,
                        DiscoverSubscriptions(appId),
                        "application/json");

                default:
                    return request.CreateResponse(
                        HttpStatusCode.BadRequest,
                        new { error = "Invalid somiod-discovery value" });
            }
        }

        /// <summary>
        /// Discover resources from a container level based on the specified discovery type.
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="containerId"></param>
        /// <param name="discoveryType"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public HttpResponseMessage DiscoverFromContainer(
     string appId,
     string containerId,
     string discoveryType,
     HttpRequestMessage request)
        {
            switch (discoveryType.ToLowerInvariant())
            {
                case "application":
                case "container":
                    return Empty(request);

                case "content-instance":
                    return request.CreateResponse(
                        HttpStatusCode.OK,
                        DiscoverContentInstances(appId, containerId),
                        "application/json");
                case "subscription":
                    return request.CreateResponse(
                        HttpStatusCode.OK,
                        DiscoverSubscriptions(appId, containerId),
                        "application/json");

                default:
                    return request.CreateResponse(
                        HttpStatusCode.BadRequest,
                        new { error = "Invalid somiod-discovery value" });
            }
        }

        /// <summary>
        /// Discover resources from a subscription level based on the specified discovery type.
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="containerId"></param>
        /// <param name="discoveryType"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public HttpResponseMessage DiscoverFromSubscription(
     string appId,
     string containerId,
     string discoveryType,
     HttpRequestMessage request)
        {
            switch (discoveryType.ToLowerInvariant())
            {
                case "application":
                case "container":
                case "content-instance":
                case "subscription":
                    return Empty(request);

                default:
                    return request.CreateResponse(
                        HttpStatusCode.BadRequest,
                        new { error = "Invalid somiod-discovery value" });
            }
        }

        /// <summary>
        /// Discover resources from a content instance level based on the specified discovery type.
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="containerId"></param>
        /// <param name="discoveryType"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public HttpResponseMessage DiscoverFromContentInstance(
     string appId,
     string containerId,
     string discoveryType,
     HttpRequestMessage request)
        {
            switch (discoveryType.ToLowerInvariant())
            {
                case "application":
                case "container":
                case "content-instance":
                case "subscription":
                    return Empty(request);

                default:
                    return request.CreateResponse(
                        HttpStatusCode.BadRequest,
                        new { error = "Invalid somiod-discovery value" });
            }
        }

        /// <summary>
        /// This method returns an empty array response with status code 200 (OK).
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private HttpResponseMessage Empty(HttpRequestMessage request)
        {
            return request.CreateResponse(
                HttpStatusCode.OK,
                Array.Empty<string>(),
                "application/json"
            );
        }

        /// <summary>
        /// This method discovers content instances, optionally filtered by application ID and container ID.
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="containerId"></param>
        /// <returns></returns>
        private IList<string> DiscoverContentInstances(
            string appId = null,
            string containerId = null)
        {
            var query = db.Applications.AsQueryable();

            if (appId != null)
                query = query.Where(a => a.ResourceName == appId);

            var data = query
                .SelectMany(a => a.Containers
                    .Where(c => containerId == null || c.ResourceName == containerId),
                    (a, c) => new
                    {
                        App = a.ResourceName,
                        Container = c.ResourceName,
                        ContentInstance = c.ContentInstances.Select(ci => ci.ResourceName)
                    })
                .ToList();

            return data
                .SelectMany(x => x.ContentInstance,
                    (x, ci) => $"/api/somiod/{x.App}/{x.Container}/{ci}")
                .ToList();
        }

        /// <summary>
        /// This discover subscriptions, optionally filtered by application ID and container ID.
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="containerId"></param>
        /// <returns></returns>
        private IList<string> DiscoverSubscriptions(
    string appId = null,
    string containerId = null)
        {
            var query = db.Applications.AsQueryable();

            if (appId != null)
                query = query.Where(a => a.ResourceName == appId);

            var data = query
                .SelectMany(a => a.Containers
                    .Where(c => containerId == null || c.ResourceName == containerId),
                    (a, c) => new
                    {
                        App = a.ResourceName,
                        Container = c.ResourceName,
                        Subs = c.Subscriptions.Select(s => s.ResourceName)
                    })
                .ToList();
            
            return data
                .SelectMany(x => x.Subs,
                    (x, sub) =>
                        $"/api/somiod/{x.App}/{x.Container}/subs/{sub}")
                .ToList();
        }

        /// <summary>
        /// Retrieves a list of container resource URIs for the specified application.
        /// </summary>
        /// <param name="appId">The unique identifier of the application for which to discover containers. If <see langword="null"/>,
        /// containers for all applications are returned.</param>
        /// <returns>A list of strings containing the resource URIs of the discovered containers. The list is empty if no
        /// containers are found.</returns>
        private IList<string> DiscoverContainers(string appId = null)
        {
            var query = db.Applications.AsQueryable();

            if (appId != null)
                query = query.Where(a => a.ResourceName == appId);

            var data = query
                .SelectMany(a => a.Containers,
                    (a, c) => new
                    {
                        App = a.ResourceName,
                        Container = c.ResourceName
                    })
                .ToList(); 

            
            return data
                .Select(x => $"/api/somiod/{x.App}/{x.Container}")
                .ToList();
        }

        /// <summary>
        /// This discovers all applications in the system.
        /// </summary>
        /// <returns></returns>
        private IList<string> DiscoverApplications()
        {
            return db.Applications
        .Select(a => a.ResourceName)
        .AsEnumerable() // muda para LINQ to Objects
        .Select(app => $"/api/somiod/{app}")
        .ToList();
        }
       
    }
}