using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace SomiodWebApplication.DTOs
{
    public class ApplicationDTO
    {
        [JsonProperty("res-type")]
        public string ResType { get; set; } = "application";

        [JsonProperty("resource-name")]
        [Column("resource_name")]
        public string ResourceName { get; set; }

        [JsonProperty("creation-datetime")]
        [Column("creation_datetime")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public string CreationDatetime { get; set; }
    }
}