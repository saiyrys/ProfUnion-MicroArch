using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Shared.Dto
{
    public class ApplicationDto
    {
        public long? UserId { get; set; }
        public string? EventId { get; set; }
    }

    public enum status_enum
    {
        PENDING,
        ACCEPTED,
        REJECTED
    }
}
