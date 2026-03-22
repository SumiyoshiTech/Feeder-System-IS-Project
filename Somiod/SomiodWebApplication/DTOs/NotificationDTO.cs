using System;
using System.Xml.Serialization;

namespace SomiodWebApplication.DTOs
{
    [XmlRoot("notification")]
    public class NotificationDTO
    {
        public NotificationDTO()
        {
            Timestamp = DateTime.UtcNow;
        }

        [XmlElement("resource")]
        public string Resource { get; set; }

        [XmlElement("event_type")]
        public int EventType { get; set; }

        [XmlElement("content")]
        public string Content { get; set; }

        [XmlElement("timestamp")]
        public DateTime Timestamp { get; set; }
    }
}
