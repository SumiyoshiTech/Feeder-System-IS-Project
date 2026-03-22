using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.AccessControl;
using System.Web;

namespace SomiodWebApplication.Services
{
    public interface IDiscoveryService
    {
        HttpResponseMessage DiscoverFromApplication(
        string appId,
        string resourceType,
        HttpRequestMessage request);


        HttpResponseMessage DiscoverRoot(
            HttpRequestMessage request,
            string discoveryType
        );
        HttpResponseMessage DiscoverFromContainer(
            string appId,
            string containerId,
            string discoveryType,
            HttpRequestMessage request);

        HttpResponseMessage DiscoverFromContentInstance(
            string appId,
            string containerId,
            string discoveryType,
            HttpRequestMessage request);

        HttpResponseMessage DiscoverFromSubscription(
            string appId,
            string containerId,
            string discoveryType,
            HttpRequestMessage request);
    }
}