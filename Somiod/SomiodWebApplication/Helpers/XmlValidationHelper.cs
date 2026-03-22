using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Schema;

namespace SomiodWebApplication.Helpers
{
    public static class XmlValidationHelper
    {
        public static bool ValidateXml(string xmlContent, string xsdPath, out string validationErrors)
        {
            validationErrors = string.Empty;

            try
            {
                var schemas = new XmlSchemaSet();
                schemas.Add(null, xsdPath);

                var settings = new XmlReaderSettings();
                settings.ValidationType = ValidationType.Schema;
                settings.Schemas = schemas;
                var sb = new StringBuilder();
                settings.ValidationEventHandler += (s, e) =>
                {
                    sb.AppendLine(e.Message);
                };

                using (var sr = new StringReader(xmlContent))
                using (var xr = XmlReader.Create(sr, settings))
                {
                    while (xr.Read()) { }
                }

                validationErrors = sb.ToString();
                return string.IsNullOrWhiteSpace(validationErrors);
            }
            catch (Exception ex)
            {
                validationErrors = ex.Message;
                return false;
            }
        }
    }
}
