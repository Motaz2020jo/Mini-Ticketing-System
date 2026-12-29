using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net.NetworkInformation;
using System.Text;
using TicketingSystem.DataAccess.Enum;

namespace TicketingSystem.DataAccess.Entity
{
    public class Ticket
    {
        public int TicketId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Priority TicketPriority { get; set; }
        public Status TicketStatus { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string CreatedBy { get; set; } = string.Empty;
        public string? AttachmentPath { get; set; }
    }
}
