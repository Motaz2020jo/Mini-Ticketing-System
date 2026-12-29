using System;
using System.Collections.Generic;
using System.Text;
using TicketingSystem.DataAccess.Enum;

namespace TicketingSystem.Application.DTO.TicketDTO
{
    public class TicketsDetailsDTO
    {
        public int TicketId { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public Priority TicketPriority { get; set; }
        public Status TicketStatus { get; set; }

        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string? AttachmentPath { get; set; }
    }
}
