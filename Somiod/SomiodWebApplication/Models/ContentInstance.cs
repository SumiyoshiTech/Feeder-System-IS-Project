using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace SomiodWebApplication.Models
{
    public class ContentInstance
    {
        public int Id { get; set; }

        [JsonProperty("resource-name")]
        [Column("resource_name")]
        public string ResourceName { get; set; }

        [JsonProperty("content-type")]
        [Column("content_type")]
        public string ContentType { get; set; }

        [JsonProperty("content")]
        public string Content { get; set; }

        [Column("parent_id")]
        public int ParentId { get; set; }

        // Navegação (opcional, mas recomendada)
        [JsonIgnore]
        public virtual Container Parent { get; set; }

        [JsonProperty("creation-datetime")]
        [Column("creation_datetime")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime CreationDatetime { get; set; }

    }
}