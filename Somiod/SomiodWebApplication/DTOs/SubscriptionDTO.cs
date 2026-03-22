using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace SomiodWebApplication.DTOs
{
   
    public class SubscriptionDTO
    {
        [JsonProperty("res-type")]
        public string ResType { get; set; } = "subscription";

        [JsonProperty("resource-name")]
        [Column("resource_name")]
        public string ResourceName { get; set; }

        [JsonProperty("evt")]
        public int Evt { get; set; }

        [JsonProperty("endpoint")]
        public string Endpoint { get; set; }

        [JsonProperty("creation-datetime")]
        [Column("creation_datetime")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public string CreationDatetime { get; set; }
    }
}