using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace SomiodWebApplication.Models
{
    public class Container
    {
        public Container()
        {
            Subscriptions = new HashSet<Subscription>();
            ContentInstances = new HashSet<ContentInstance>();
        }
        public int Id { get; set; }

        [JsonProperty("resource-name")]
        [Column("resource_name")]
        public string ResourceName { get; set; }

        public virtual ICollection<Subscription> Subscriptions { get; set; }
        public virtual ICollection<ContentInstance> ContentInstances { get; set; }
        
        [JsonIgnore]
        public virtual Application Parent { get; set; }

        [Column("parent_id")]
        public int ParentId { get; set; }

        



        [JsonProperty("creation-datetime")]
        [Column("creation_datetime")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime CreationDatetime { get; set; }
    }
}