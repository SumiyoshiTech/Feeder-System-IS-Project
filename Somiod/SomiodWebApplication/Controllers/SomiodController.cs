using Microsoft.Ajax.Utilities;
using SomiodWebApplication.DBContext;
using SomiodWebApplication.DTOs;
using SomiodWebApplication.Helpers;
using SomiodWebApplication.Models;
using SomiodWebApplication.Requests;
using SomiodWebApplication.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using uPLibrary.Networking.M2Mqtt;
using uPLibrary.Networking.M2Mqtt.Messages;

namespace SomiodWebApplication.Controllers
{
    [RoutePrefix("api/somiod")]
    public class SomiodController : ApiController
    {
        private readonly IDiscoveryService discoveryService;
        private readonly SomiodContextBD db;
        private readonly NotificationSender notificationSender;
        private readonly string xsdPath;
        private static MqttClient mqttClient;
        public SomiodController(IDiscoveryService discoveryService, SomiodContextBD db)
        {
            this.discoveryService = discoveryService;
            this.db = db;
            var appData = HttpContext.Current.Server.MapPath("~/App_Data");
            xsdPath = System.IO.Path.Combine(appData, "notification.xsd");
            notificationSender = new NotificationSender(appData);
        }
        // GET: Somiod

        /// <summary>
        /// GET api/somiod/{app_id} - Retrieves information about a specific application.
        /// If the header "somiod-discovery" is present, it handles discovery requests, which use as the root the application given.
        /// </summary>
        /// <param name="app_id"></param>
        /// <returns></returns>
        [Route("{app_id}")]
        [HttpGet]
        public HttpResponseMessage GetApp(string app_id)
        {
            try
            {
                IEnumerable<string> discoveryHeader;
                bool isDiscovery = Request.Headers.TryGetValues("somiod-discovery", out discoveryHeader);

                // --------------------------------------------------------------
                // STANDARD GET (no discovery header)
                // --------------------------------------------------------------
                if (!isDiscovery)
                {

                    var app = db.Applications
                    .Where(a => a.ResourceName == app_id)
                    .Select(a => new
                    {
                        res_type = "application",
                        resource_name = a.ResourceName,
                        creation_datetime = a.CreationDatetime.ToString("s")
                    })
                    .FirstOrDefault();

                    if (app == null)
                        return Request.CreateResponse(
                            HttpStatusCode.NotFound,
                            new { error = "Application not found" },
                            "application/json"
                        );

                    return Request.CreateResponse(
                        HttpStatusCode.OK,
                        app,
                        "application/json"
                    );
                }

                return discoveryService.DiscoverFromApplication(app_id, discoveryHeader.First(), Request);
            }
            catch (Exception ex)
            {
                // Return error details for debugging purposes
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { error = ex.Message }, "application/json");
            }
        }

        /// <summary>
        /// GET api/somiod/{app_id}/{container_id}/subs/{sub_id} - Retrieves a specific subscription within a container of an application.
        /// </summary>
        /// <param name="app_id"></param>
        /// <param name="container_id"></param>
        /// <param name="sub_id"></param>
        /// <returns></returns>
        [Route("{app_id}/{container_id}/subs/{sub_id}")]
        [HttpGet]
        public HttpResponseMessage GetSubscription(string app_id, string container_id, string sub_id)
        {
            try
            {
                IEnumerable<string> discoveryHeader;
                bool isDiscovery = Request.Headers.TryGetValues("somiod-discovery", out discoveryHeader);

                
                if (isDiscovery)
                {
                    return discoveryService.DiscoverFromSubscription(
                        app_id,
                        container_id,
                        discoveryHeader.First(),
                        Request);
                }
                    // 1. Verificar aplicação
                    var app = db.Applications
                .FirstOrDefault(a => a.ResourceName == app_id);

                if (app == null)
                    return Request.CreateResponse(
                        HttpStatusCode.NotFound,
                        new { error = "Application not found" },
                        "application/json"
                    );

                // 2. Verificar container na aplicação
                var container = db.Containers
                    .FirstOrDefault(c =>
                        c.ResourceName == container_id &&
                        c.ParentId == app.Id);

                if (container == null)
                    return Request.CreateResponse(
                        HttpStatusCode.NotFound,
                        new { error = "Container not found" },
                        "application/json"
                    );

                // 3. Obter subscription
                var subscription = db.Subscriptions
                    .FirstOrDefault(s =>
                        s.ResourceName == sub_id &&
                        s.ParentId == container.Id);

                if (subscription == null)
                    return Request.CreateResponse(
                        HttpStatusCode.NotFound,
                        new { error = "Subscription not found" },
                        "application/json"
                    );

                // 4. Resposta DTO conforme enunciado
                var responseDTO = new SubscriptionDTO
                {
                    ResourceName = subscription.ResourceName,
                    Evt = subscription.Evt,
                    Endpoint = subscription.Endpoint,
                    CreationDatetime = subscription.CreationDatetime.ToString("s")
                };

                return Request.CreateResponse(
                    HttpStatusCode.OK,
                    responseDTO,
                    "application/json"
                );
            }
            catch (Exception ex)
            {
                // Return error details for debugging purposes
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { error = ex.Message }, "application/json");
            }
        }

        /// <summary>
        /// GET api/somiod/{app_id}/{container_id}/{datatype} - retrieves a specific content-instance within a container of a given application.
        /// </summary>
        /// <param name="app_id"></param>
        /// <param name="container_id"></param>
        /// <param name="datatype"></param>
        /// <returns></returns>
        [Route("{app_id}/{container_id}/{datatype}")]
        [HttpGet]
        public HttpResponseMessage GetContentInstance(string app_id, string container_id, string datatype)
        {
            try
            {
                IEnumerable<string> discoveryHeader;
                bool isDiscovery = Request.Headers.TryGetValues("somiod-discovery", out discoveryHeader);

                if (isDiscovery)
                {
                    return discoveryService.DiscoverFromContentInstance(
                        app_id,
                        container_id,
                        discoveryHeader.First(),
                        Request);
                }
                // 1. Verificar aplicação
                var app = db.Applications
                    .FirstOrDefault(a => a.ResourceName == app_id);

                if (app == null)
                    return Request.CreateResponse(
                        HttpStatusCode.NotFound,
                        new { error = "Application not found" },
                        "application/json"
                    );

                // 2. Verificar container na aplicação
                var container = db.Containers
                    .FirstOrDefault(c =>
                        c.ResourceName == container_id &&
                        c.ParentId == app.Id);

                if (container == null)
                    return Request.CreateResponse(
                        HttpStatusCode.NotFound,
                        new { error = "Container not found" },
                        "application/json"
                    );
                var ci = db.ContentInstances.FirstOrDefault(s =>
                                                 s.ResourceName == datatype &&
                                                 s.ParentId == container.Id);

                if (ci == null)
                    return Request.CreateResponse(HttpStatusCode.NotFound,
                        new { error = "Content-instance not found" });

                var responseDTO = new ContentInstanceDTO
                {
                    ResourceName = ci.ResourceName,
                    ContentType = ci.ContentType,
                    Content = ci.Content,
                    CreationDatetime = ci.CreationDatetime.ToString("s")
                };

                return Request.CreateResponse(HttpStatusCode.OK, responseDTO, "application/json");
            }
            catch (Exception ex)
            {
                // Return error details for debugging purposes
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { error = ex.Message }, "application/json");
            }
        }

        /// <summary>
        /// GET api/somiod - Handles discovery requests by processing the "somiod-discovery" HTTP header and returning the appropriate
        /// discovery response.
        /// </summary>
        /// <remarks>This endpoint expects a "somiod-discovery" header in the incoming HTTP request. If
        /// the header is not present, the request is rejected with a 406 Not Acceptable response.</remarks>
        /// <returns>An <see cref="HttpResponseMessage"/> containing the discovery response if the "somiod-discovery" header is
        /// present; otherwise, a response with status code 406 (Not Acceptable).</returns>
        [Route("")]
        [HttpGet]
        public HttpResponseMessage DiscoverPath()
        {
            try
            {
                IEnumerable<string> discoveryHeader;
                bool isDiscovery = Request.Headers.TryGetValues("somiod-discovery", out discoveryHeader);

                if (!isDiscovery)
                {
                    return Request.CreateResponse(HttpStatusCode.NotAcceptable);
                }
                string mediaType = GetResponseMediaType(Request);

                

                return discoveryService.DiscoverRoot(Request, discoveryHeader.First());
            }
            catch (Exception ex)
            {
                // Return error details for debugging purposes
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { error = ex.Message }, "application/json");
            }
        }
        /// <summary>
        /// POST api/somiod -Creates a new application
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("")]
        [HttpPost]
        public async Task<HttpResponseMessage> PostApplication([FromBody] SomiodRequest request)
        {
            try
            {

                

                // Se o cliente enviou nome
                if (!string.IsNullOrWhiteSpace(request.ResourceName))
                {
                    bool exists = db.Applications
                        .Any(a => a.ResourceName == request.ResourceName);

                    if (exists)
                    {
                        return Request.CreateResponse(
                            HttpStatusCode.Conflict,
                            new { error = "Application with this resource-name already exists" },
                            "application/json");
                    }

                    

                    
                }
                else
                {
                    // Gerar nome automaticamente
                    if (string.IsNullOrWhiteSpace(request.ResourceName))
                    {
                        request.ResourceName = NameGenerator.GenerateResourceName("app");
                    }

                    
                }

                // Criar Application já com nome válido
                var app = new Application
                {
                    ResourceName = request.ResourceName
                };

                db.Applications.Add(app);
                await db.SaveChangesAsync();

                // Criar DTO para resposta (igual aos outros métodos)
                var responseDto = new ApplicationDTO
                {
                    ResourceName = app.ResourceName,
                    CreationDatetime = app.CreationDatetime.ToString("s")
                };

                // Configurar explicitamente a resposta como JSON
                var response = Request.CreateResponse(HttpStatusCode.Created, responseDto);
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                return response;
            }
            catch (Exception ex)
            {
                // Return error details for debugging purposes
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { error = ex.Message }, "application/json");
            }
        }

        /// <summary>
        /// POST api/somiod/{app_id}/{container_id}/subs - creates a new subscription under a specific container within an spefic application.
        /// </summary>
        /// <param name="app_id"></param>
        /// <param name="container_id"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("{app_id}/{container_id}/subs")]
        [HttpPost]
        public async Task<HttpResponseMessage> PostSubscription(string app_id, string container_id, [FromBody] SubscriptionRequest request)
        {
            try
            {
                if (request == null ||
                    request.ResType != "subscription" ||
                    string.IsNullOrWhiteSpace(request.Endpoint) ||
                    request.Evt < 1 || request.Evt > 2)
                {
                    return Request.CreateResponse(
                        HttpStatusCode.BadRequest,
                        new { error = "Invalid subscription request" },
                        "application/json"
                    );
                }
                if (string.IsNullOrWhiteSpace(request.ResourceName))
                {
                    request.ResourceName = NameGenerator.GenerateResourceName("sub");
                }
                var container = db.Containers
                    .FirstOrDefault(c => c.ResourceName == container_id);
                if (container == null)
                {
                    return Request.CreateResponse(
                        HttpStatusCode.NotFound,
                        new { error = "Container not found in application" },
                        "application/json"
                    );
                }
                var app = db.Applications.FirstOrDefault(a => a.ResourceName == app_id);
                if (app == null)
                {
                    return Request.CreateResponse(
                        HttpStatusCode.NotFound,
                        new { error = "Application not found" },
                        "application/json"
                    );
                }
                if (container.ParentId != app.Id)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "The container doesn't exist in the application");
                }

                var isExistingSub = db.Subscriptions
                    .Any(s => s.ResourceName == request.ResourceName && s.ParentId == container.Id);
                if (isExistingSub)
                {
                    return Request.CreateResponse(
                        HttpStatusCode.Conflict,
                        new { error = "Subscription with same resource-name already exists in container" },
                        "application/json"
                    );
                }

                if (container == null)
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Container not found");

                var subscription = new Subscription
                {
                    ResourceName = request.ResourceName,
                    Evt = request.Evt,
                    Endpoint = request.Endpoint,
                    ParentId = container.Id
                };




                db.Subscriptions.Add(subscription);
                await db.SaveChangesAsync();


                var responseDto = new SubscriptionDTO
                {
                    ResourceName = subscription.ResourceName,
                    Evt = subscription.Evt,
                    Endpoint = subscription.Endpoint,
                    CreationDatetime = subscription.CreationDatetime.ToString("s")
                };
                return Request.CreateResponse(HttpStatusCode.Created, responseDto, "application/json");
            }
            catch (Exception ex)
            {
                // Return error details for debugging purposes
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { error = ex.Message }, "application/json");
            }
        }

        /// <summary>
        /// POST api/somiod/{app_id}/{container_id} - creates a new content-instance under a specific container within a given application.
        /// </summary>
        /// <param name="app_id"></param>
        /// <param name="container_id"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("{app_id}/{container_id}")]
        [HttpPost]
        public async Task<HttpResponseMessage> PostContentInstance(
                string app_id, string container_id, [FromBody] ContentInstanceRequest request)
        {
            if (request == null ||
                request.ResType != "content-instance"|| 
                string.IsNullOrWhiteSpace(request.Content)||
                string.IsNullOrEmpty(request.ContentType))
                return Request.CreateResponse(HttpStatusCode.BadRequest);

            if (string.IsNullOrWhiteSpace(request.ResourceName))
            {
                request.ResourceName = NameGenerator.GenerateResourceName("cont_i");
            }

            // Guarda ContentInstance no banco
            var container = db.Containers.FirstOrDefault(c => c.ResourceName == container_id);
            if (container == null) return Request.CreateResponse(HttpStatusCode.NotFound);

            var isExistingCI = db.ContentInstances
                .Any(ci => ci.ResourceName == request.ResourceName && ci.ParentId == container.Id);

            if (isExistingCI)
            {
                return Request.CreateResponse(
                    HttpStatusCode.Conflict,
                    new { error = "Content-instance with same resource-name already exists in container" },
                    "application/json"
                );
            }
                var contentInstance = new ContentInstance
            {
                ResourceName = request.ResourceName,
                ContentType = request.ContentType,
                Content = request.Content,
                ParentId = container.Id
            };
            db.ContentInstances.Add(contentInstance);
            await db.SaveChangesAsync();

            if (container.ResourceName=="DispenserStatus")
            {
                // 2. Publicar no MQTT para os subscritores
                PublishToMqtt(container.ResourceName, request.Content);
            }

            return Request.CreateResponse(HttpStatusCode.Created, contentInstance);
        }

        private void EnsureMqttClient()
        {
            if (mqttClient == null)
            {
                mqttClient = new MqttClient("127.0.0.1");
                mqttClient.Connect(Guid.NewGuid().ToString());
            }
        }

        private void PublishToMqtt(string containerName, string content)
        {
            EnsureMqttClient();

            string topic = $"api/somiod/PetFeederSystem/{containerName}";

            mqttClient.Publish(
                topic,
                Encoding.UTF8.GetBytes(content),
                MqttMsgBase.QOS_LEVEL_AT_LEAST_ONCE,  // garante entrega
                false  // retain
            );
        }


        /// <summary>
        /// POST api/somiod/{app_id} - creates a new container under a specific application.
        /// </summary>
        /// <param name="app_id"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("{app_id}")]
        [HttpPost]
        public async Task<HttpResponseMessage> PostContainer(
            string app_id,
            [FromBody] SomiodRequest request)
        {
            try
            {
                // 1. Valida body
                if (request == null ||
                    request.ResType != "container")
                {
                    return Request.CreateResponse(
                        HttpStatusCode.BadRequest,
                        new { error = "Invalid request body" },
                        "application/json"
                    );
                }

                if (string.IsNullOrWhiteSpace(request.ResourceName))
                {
                    request.ResourceName = NameGenerator.GenerateResourceName("container");
                }

                // 2. Verifica aplicação pai
                var app = db.Applications
                    .FirstOrDefault(a => a.ResourceName == app_id);

                if (app == null)
                    return Request.CreateResponse(
                        HttpStatusCode.NotFound,
                        new { error = "Application not found" },
                        "application/json"
                    );

                // Verifica conflito de nomes
                bool nameConflict = db.Containers.Any(c =>
                                c.ParentId == app.Id &&
                                c.ResourceName == request.ResourceName);

                if (nameConflict)
                    return Request.CreateResponse(
                        HttpStatusCode.Conflict,
                        new { error = "Container with same resource-name already exists" },
                        "application/json"
                    );

                // 3. Cria container
                var container = new Models.Container
                {
                    ResourceName = request.ResourceName,
                    ParentId = app.Id
                };

                db.Containers.Add(container);
                await db.SaveChangesAsync();

                var responseDTO = new ContainerDTO
                {
                    ResourceName = container.ResourceName,
                    CreationDatetime = container.CreationDatetime.ToString("s")
                };

                // 4. Resposta conforme enunciado
                return Request.CreateResponse(
                    HttpStatusCode.Created,
                    responseDTO,
                    "application/json"
                );
            }
            catch (Exception ex)
            {
                // Return error details for debugging purposes
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { error = ex.Message }, "application/json");
            }
        }


        //put methods
        /// <summary>
        /// PUT /api/somiod/{app_id}/{container_id} - Updates an existing container within a specific application.
        /// </summary>
        /// <param name="app_id"></param>
        /// <param name="container_id"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("{app_id}/{container_id}")]
        [HttpPut]
        public HttpResponseMessage PutContainer(string app_id, string container_id, [FromBody] SomiodRequest request)
        {
            try
            {
                // 1. Validar body
                if (request == null ||
                    request.ResType != "container" ||
                    string.IsNullOrWhiteSpace(request.ResourceName))
                {
                    return Request.CreateResponse(
                        HttpStatusCode.BadRequest,
                        new { error = "Invalid request body" },
                        "application/json"
                    );
                }

                // 2. Verificar aplicação
                var app = db.Applications
                    .FirstOrDefault(a => a.ResourceName == app_id);

                if (app == null)
                    return Request.CreateResponse(
                        HttpStatusCode.NotFound,
                        new { error = "Application not found" },
                        "application/json"
                    );

                // 3. Obter container pelo resource-name
                var container = db.Containers
                    .FirstOrDefault(c =>
                        c.ResourceName == container_id &&
                        c.ParentId == app.Id);

                if (container == null)
                    return Request.CreateResponse(
                        HttpStatusCode.NotFound,
                        new { error = "Container not found" },
                        "application/json"
                    );

                bool nameConflict = db.Containers.Any(c =>
                                c.ParentId == app.Id &&
                                c.ResourceName == request.ResourceName &&
                                c.Id != container.Id);

                if (nameConflict)
                    return Request.CreateResponse(
                        HttpStatusCode.Conflict,
                        new { error = "Container with same resource-name already exists" },
                        "application/json"
                    );

                // 4. Atualizar APENAS propriedades permitidas
                container.ResourceName = request.ResourceName;

                db.SaveChanges();

                var responseDTO = new ContainerDTO
                {
                    ResourceName = container.ResourceName,
                    CreationDatetime = container.CreationDatetime.ToString("s")
                };


                // 5. Resposta conforme enunciado
                return Request.CreateResponse(
                    HttpStatusCode.OK,
                    responseDTO,
                    "application/json"
                );
            }
            catch (Exception ex)
            {
                // Return error details for debugging purposes
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { error = ex.Message }, "application/json");
            }
        }

        /// <summary>
        /// PUT /api/somiod/{app_id} - Updates an existing application.
        /// </summary>
        /// <param name="app_id"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("{app_id}")]
        [HttpPut]
        public HttpResponseMessage PutApplication(string app_id, [FromBody] SomiodRequest request)
        {
            try
            {
                if (request == null ||
                        request.ResType != "application" ||
                        string.IsNullOrWhiteSpace(request.ResourceName))
                {
                    return Request.CreateResponse(
                        HttpStatusCode.BadRequest,
                        new { error = "Invalid request body" },
                        "application/json"
                    );
                }


                var application = db.Applications
                    .FirstOrDefault(a => a.ResourceName == app_id);

                if (application == null)
                    return Request.CreateResponse(HttpStatusCode.NotFound);

                bool nameConflict = db.Applications.Any(a =>
                    a.ResourceName == request.ResourceName &&
                    a.Id != application.Id);

                if (nameConflict)
                    return Request.CreateResponse(
                        HttpStatusCode.Conflict,
                        new { error = "Application with same resource-name already exists" },
                        "application/json"
                    );

                application.ResourceName = request.ResourceName;

                db.SaveChanges();

                var responseDTO = new ApplicationDTO
                {
                    ResourceName = application.ResourceName,
                    CreationDatetime = application.CreationDatetime.ToString("s")
                };
                return Request.CreateResponse(HttpStatusCode.OK, responseDTO, "application/json");
            }
            catch (Exception ex)
            {
                // Return error details for debugging purposes
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { error = ex.Message }, "application/json");
            }
        }

        /// <summary>
        /// PUT /api/somiod/{app_id}/{container_id}/{ci_id} - Doesn't allows updates on an existing content-instance within a specific container of a given application.
        /// </summary>
        /// <returns></returns>
        [Route("{app_id}/{container_id}/{ci_id}")]
        [HttpPut]
        public HttpResponseMessage PutContentInstance()
        {
            return Request.CreateResponse(HttpStatusCode.MethodNotAllowed);
        }

        /// <summary>
        /// PUT /api/somiod/{app_id}/{container_id}/subs/{sub_id} - Doesn't allows updates on an existing content-instance within a specific container of a given application.
        /// </summary>
        /// <returns></returns>
        [Route("{app_id}/{container_id}/subs/{sub_id}")]
        [HttpPut]
        public HttpResponseMessage PutSubscription()
        {
            return Request.CreateResponse(HttpStatusCode.MethodNotAllowed);
        }


        //delete methods


        /// <summary>
        ///     Deletes an application and all its associated containers, content-instances, and subscriptions.
        /// </summary>
        /// <param name="app_id"></param>
        /// <returns></returns>
        [Route("{app_id}")]
        [HttpDelete]
        public HttpResponseMessage DeleteApp(string app_id)
        {
            try
            {
                var application = db.Applications
                    .FirstOrDefault(a => a.ResourceName == app_id);

                if (application == null)
                {
                    return Request.CreateResponse(
                        HttpStatusCode.NotFound,
                        new { error = "Application not found" },
                        "application/json"
                    );
                }

                // 2. Remover APENAS a aplicação
                db.Applications.Remove(application);

                // 3. BD faz cascade delete automaticamente
                db.SaveChanges();

                // 4. Resposta conforme REST
                return Request.CreateResponse(
                    HttpStatusCode.OK,
                    new
                    {
                        res_type = "application",
                        resource_name = app_id,
                        message = "Application deleted"
                    },
                    "application/json"
                );
            }
            catch (Exception ex)
            {
                // Return error details for debugging purposes
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { error = ex.Message }, "application/json");
            }
        }
        /// <summary>
        /// DELETE /api/somiod/{app_id}/{container_id}
        /// Deletes a container and all its associated content-instances, and subscriptions.
        /// </summary>
        /// <param name="app_id"></param><param name="container_id"></param>
        /// <returns>Information of container that was deleted if succesfull</returns>
        /// <return>If not succesful, it either returns not found if it can't find the container in the path given</return>

        [Route("{app_id}/{container_id}")]
        [HttpDelete]
        public HttpResponseMessage DeleteContainer(string app_id, string container_id)
        {
            try
            {
                var application = db.Applications
                    .FirstOrDefault(a => a.ResourceName == app_id);

                if (application == null)
                {
                    return Request.CreateResponse(
                        HttpStatusCode.NotFound,
                        new { error = "Application not found" },
                        "application/json"
                    );
                }

                var container = db.Containers
                    .FirstOrDefault(c =>
                        c.ResourceName == container_id &&
                        c.ParentId == application.Id);

                if (container == null)
                {
                    return Request.CreateResponse(
                        HttpStatusCode.NotFound,
                        new { error = "Container not found" },
                        "application/json"
                    );
                }

                // 2. Remover APENAS a aplicação
                db.Containers.Remove(container);

                // 3. BD faz cascade delete automaticamente
                db.SaveChanges();

                // 4. Resposta conforme REST
                return Request.CreateResponse(
                HttpStatusCode.OK,
                new
                {
                    res_type = "container",
                    resource_name = container_id,
                    message = "Container deleted"
                },
                "application/json"
                );
            }
            catch (Exception ex)
            {
                // Return error details for debugging purposes
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { error = ex.Message }, "application/json");

            }
        }

        /// <summary>
        /// DELETE /api/somiod/{app_id}/{container_id}/{ci_id} - Deletes a specific content-instance within a container of a given application.
        /// </summary>
        /// <param name="app_id"></param>
        /// <param name="container_id"></param>
        /// <param name="ci_id"></param>
        /// <returns>Information of Content Instance that was deleted if everything was correct</returns>
        [Route("{app_id}/{container_id}/{ci_id}")]
        [HttpDelete]
        public HttpResponseMessage DeleteContentInstance(
            string app_id,
            string container_id,
            string ci_id)
        {
            try
            {
                var application = db.Applications
                    .FirstOrDefault(a => a.ResourceName == app_id);

                if (application == null)
                {
                    return Request.CreateResponse(
                        HttpStatusCode.NotFound,
                        new { error = "Application not found" },
                        "application/json"
                    );
                }

                var container = db.Containers
                    .FirstOrDefault(c =>
                        c.ResourceName == container_id &&
                        c.ParentId == application.Id);

                if (container == null)
                {
                    return Request.CreateResponse(
                        HttpStatusCode.NotFound,
                        new { error = "Container not found" },
                        "application/json"
                    );
                }

                var contentInstance = db.ContentInstances
                .FirstOrDefault(ci =>
                    ci.ResourceName == ci_id &&
                    ci.ParentId == container.Id);

                if (contentInstance == null)
                    return Request.CreateResponse(
                        HttpStatusCode.NotFound,
                        new { error = "Content-instance not found" },
                        "application/json"
                    );

                // 2. Remover
                db.ContentInstances.Remove(contentInstance);
                db.SaveChanges();

                // 3. Resposta correta
                return Request.CreateResponse(
                    HttpStatusCode.OK,
                    new
                    {
                        res_type = "content-instance",
                        resource_name = ci_id,
                        message = "Content-instance deleted"
                    },
                    "application/json"
                );
            }
            catch (Exception ex)
            {
                // Return error details for debugging purposes
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { error = ex.Message }, "application/json");
            }
        }

        /// <summary>
        /// DELETE /api/somiod/{app_id}/{container_id}/subs/{sub_id} - Deletes a specific subscription within a container of an application.
        /// </summary>
        /// <param name="app_id"></param>
        /// <param name="container_id"></param>
        /// <param name="sub_id"></param>
        /// <returns>Subscription data that was deleted if everything is correct</returns>
        [Route("{app_id}/{container_id}/subs/{sub_id}")]
        [HttpDelete]
        public HttpResponseMessage DeleteSubscription(
            string app_id,
            string container_id,
            string sub_id)
        {
            try
            {
                var application = db.Applications
                    .FirstOrDefault(a => a.ResourceName == app_id);

                if (application == null)
                {
                    return Request.CreateResponse(
                        HttpStatusCode.NotFound,
                        new { error = "Application not found" },
                        "application/json"
                    );
                }

                var container = db.Containers
                    .FirstOrDefault(c =>
                        c.ResourceName == container_id &&
                        c.ParentId == application.Id);

                if (container == null)
                {
                    return Request.CreateResponse(
                        HttpStatusCode.NotFound,
                        new { error = "Container not found" },
                        "application/json"
                    );
                }

                var subscription = db.Subscriptions
                .FirstOrDefault(s =>
                    s.ResourceName == sub_id &&
                    s.ParentId == container.Id);

                if (subscription == null)
                    return Request.CreateResponse(
                        HttpStatusCode.NotFound,
                        new { error = "Content-instance not found" },
                        "application/json"
                    );

                // 2. Remover
                db.Subscriptions.Remove(subscription);
                db.SaveChanges();

                // 3. Resposta correta
                return Request.CreateResponse(
                    HttpStatusCode.OK,
                    new
                    {
                        res_type = "subscription",
                        resource_name = sub_id,
                        message = "Subscription deleted"
                    },
                    "application/json"
                );
            }
            catch (Exception ex)
            {
                // Return error details for debugging purposes
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { error = ex.Message }, "application/json");
            }
        }

        /// <summary>
        /// GET /api/somiod/{app_id}/notifications - Lists saved notification XMLs for an application.
        /// GET /api/somiod/{app_id}/notifications/{fileName} - Retrieves a specific notification XML file.
        /// </summary>
        [Route("{app_id}/notifications")]
        [HttpGet]
        public HttpResponseMessage GetNotifications(string app_id)
        {
            try
            {
                var appData = HttpContext.Current.Server.MapPath("~/App_Data");
                var dir = System.IO.Path.Combine(appData, app_id);

                if (!System.IO.Directory.Exists(dir))
                {
                    // Return empty list for non-existing application folder
                    return Request.CreateResponse(HttpStatusCode.OK, new object[0], "application/json");
                }

                var files = System.IO.Directory.GetFiles(dir, "*.xml")
                    .OrderByDescending(f => System.IO.File.GetCreationTimeUtc(f))
                    .Select(f => new
                    {
                        fileName = System.IO.Path.GetFileName(f),
                        creation_datetime = System.IO.File.GetCreationTimeUtc(f).ToString("s")
                    })
                    .ToList();

                return Request.CreateResponse(HttpStatusCode.OK, files, "application/json");
            }
            catch (Exception ex)
            {
                // Return error details for debugging purposes
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { error = ex.Message }, "application/json");
            }
        }

        [Route("{app_id}/notifications/{fileName}")]
        [HttpGet]
        public HttpResponseMessage GetNotificationFile(string app_id, string fileName)
        {
            try
            {
                var appData = HttpContext.Current.Server.MapPath("~/App_Data");
                var dir = System.IO.Path.Combine(appData, app_id);
                if (!System.IO.Directory.Exists(dir))
                    return Request.CreateResponse(HttpStatusCode.NotFound, new { error = "Application notifications folder not found" }, "application/json");

                // Prevent path traversal
                var fullPath = System.IO.Path.GetFullPath(System.IO.Path.Combine(dir, fileName));
                if (!fullPath.StartsWith(System.IO.Path.GetFullPath(dir), StringComparison.OrdinalIgnoreCase) || !System.IO.File.Exists(fullPath))
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, new { error = "File not found" }, "application/json");
                }

                var xml = System.IO.File.ReadAllText(fullPath);
                var resp = Request.CreateResponse(HttpStatusCode.OK);
                resp.Content = new StringContent(xml, System.Text.Encoding.UTF8, "application/xml");
                return resp;
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { error = ex.Message }, "application/json");
            }
        }

        private string GetResponseMediaType(HttpRequestMessage request)
        {
            // tenta usar Accept
            var accept = request.Headers.Accept.FirstOrDefault();
            if (accept != null)
                return accept.MediaType;

            // fallback
            return "application/json";
        }
    }

}
       