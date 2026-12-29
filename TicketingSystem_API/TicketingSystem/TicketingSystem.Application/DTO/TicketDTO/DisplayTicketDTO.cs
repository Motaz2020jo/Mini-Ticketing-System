using System;
using System.Collections.Generic;
using System.Text;
using TicketingSystem.DataAccess.Enum;

namespace TicketingSystem.Application.DTO.TicketDTO
{
    public class DisplayTicketDTO
    {
        public int TicketId { get; set; }
        public string Title { get; set; } = string.Empty;
        public Priority TicketPriority { get; set; }
        public Status TicketStatus { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string CreatedBy { get; set; } = string.Empty;
        public string? AttachmentPath { get; set; }
    }
}
