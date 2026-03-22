using SomiodWebApplication.Helpers;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Hosting;
using System.Web.Http;

namespace SomiodWebApplication.Controllers
{
    [RoutePrefix("api/somiod")]
    public class NotificationsController : ApiController
    {
        [Route("{app_id}/notifications")]
        [HttpPost]
        public HttpResponseMessage ReceiveNotification(string app_id)
        {
            var content = Request.Content.ReadAsStringAsync().Result;
            var appData = HostingEnvironment.MapPath("~/App_Data");
            var xsdPath = Path.Combine(appData, "notification.xsd");

            if (string.IsNullOrWhiteSpace(content))
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Empty body");

            if (XmlValidationHelper.ValidateXml(content, xsdPath, out string errors))
            {
                var dir = Path.Combine(appData, app_id);
                Directory.CreateDirectory(dir);
                var fileName = $"received_{System.DateTime.UtcNow:yyyyMMddHHmmss}_{System.Guid.NewGuid()}.xml";
                var path = Path.Combine(dir, fileName);
                File.WriteAllText(path, content, Encoding.UTF8);
                return Request.CreateResponse(HttpStatusCode.OK, "Notification received and saved");
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new { error = "Invalid XML", details = errors });
            }
        }
    }
}
