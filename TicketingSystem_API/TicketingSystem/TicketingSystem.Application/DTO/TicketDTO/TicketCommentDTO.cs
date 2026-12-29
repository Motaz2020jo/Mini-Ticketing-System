using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TicketingSystem.Application.DTO.TicketDTO
{
    public class TicketCommentDTO
    {
        public string? CommentText { get; set; }

        [Required(ErrorMessage = "CommentedBy is required.")]
        public string CommentedBy { get; set; } = string.Empty;
        public DateTime CommentDate { get; set; }
    }
}
