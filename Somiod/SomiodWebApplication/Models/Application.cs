using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace SomiodWebApplication.Models
{
    public class Application
    {
        public Application()
        {
            Containers = new HashSet<Container>();
        }
        public int Id { get; set; }

        [JsonProperty("resource-name")]
        [Column("resource_name")]
        public string ResourceName { get; set; }

        //public List<Container> Containers { get; set; }

        public virtual ICollection<Container> Containers { get; set; }

        [JsonProperty("creation-datetime")]
        [Column("creation_datetime")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime CreationDatetime { get; set; }
    }
}