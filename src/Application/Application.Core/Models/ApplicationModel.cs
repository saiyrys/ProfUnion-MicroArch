using Application.Shared.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Core.Models
{
    public class ApplicationModel
    {
        [Column("id")]
        public string? Id { get; set; }
        [Column("eventId")]
        public string? EventId { get; set; }
        [Column("userId")]
        public long UserId { get; set; }
        [Column("status")]
        public status_enum Status { get; set; }
        [Column("createdAt")]
        public DateTime CreatedAt { get; set; }
        [Column("updatedAt")]
        public DateTime UpdatedAt { get; set; }

        public ApplicationModel()
        {
            Id = Guid.NewGuid().ToString();
            CreatedAt = DateTime.Now;
            UpdatedAt = CreatedAt;
        }
    }
}
