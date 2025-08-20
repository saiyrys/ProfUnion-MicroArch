using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Events.Domain.Models
{
    public class OutBox
    {
        [Column("eventtype")]
        public string? EventType { get; set; }
        [Column("payload", TypeName = "jsonb")]
        public string? Payload { get; set; }
        [Column("createdat")]
        public DateTime CreatedAt { get; set; }
        [Column("processed")]
        public bool Processed { get; set; } = false;
    }
}
