using SomiodWebApplication.DTOs;
using SomiodWebApplication.Helpers;
using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace SomiodWebApplication.Services
{
    public class NotificationSender
    {
        private readonly string baseSavePath;
        private readonly HttpClient httpClient;

        public NotificationSender(string baseSavePath)
        {
            this.baseSavePath = baseSavePath;
            this.httpClient = new HttpClient();
        }

        public NotificationSender(string baseSavePath, HttpClient client)
        {
            this.baseSavePath = baseSavePath;
            this.httpClient = client ?? new HttpClient();
        }

        public string SerializeToXml(NotificationDTO dto)
        {
            var xs = new XmlSerializer(typeof(NotificationDTO));
            using (var sw = new StringWriter())
            {
                var ns = new XmlSerializerNamespaces();
                ns.Add(string.Empty, string.Empty);
                xs.Serialize(sw, dto, ns);
                return sw.ToString();
            }
        }

        public bool SaveXml(string appResourceName, string xmlContent, out string savedPath)
        {
            savedPath = null;
            try
            {
                var dir = Path.Combine(baseSavePath, appResourceName);
                Directory.CreateDirectory(dir);
                var fileName = $"notification_{DateTime.UtcNow:yyyyMMddHHmmss}_{Guid.NewGuid()}.xml";
                var path = Path.Combine(dir, fileName);
                File.WriteAllText(path, xmlContent, Encoding.UTF8);
                savedPath = path;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool ValidateXml(string xmlContent, string xsdPath, out string errors)
        {
            return XmlValidationHelper.ValidateXml(xmlContent, xsdPath, out errors);
        }

        public async Task<HttpResponseMessage> SendAsync(string endpoint, string xmlContent)
        {
            var content = new StringContent(xmlContent, Encoding.UTF8, "application/xml");
            try
            {
                return await httpClient.PostAsync(endpoint, content);
            }
            catch (Exception ex)
            {
                // Return a failed response like wrapping exception
                var resp = new HttpResponseMessage(System.Net.HttpStatusCode.BadGateway)
                {
                    ReasonPhrase = ex.Message
                };
                return resp;
            }
        }
    }
}
