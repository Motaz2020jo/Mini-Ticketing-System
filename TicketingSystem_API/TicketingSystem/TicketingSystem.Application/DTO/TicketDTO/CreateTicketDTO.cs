using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TicketingSystem.DataAccess.Enum;


namespace TicketingSystem.Application.DTO.TicketDTO
{
    public class CreateTicketDTO
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(100, ErrorMessage = "Description cannot exceed 1000 characters.")]
        public string Description { get; set; } = string.Empty;

        //public IFormFile? Attachment { get; set; }
        public string? AttachmentPath { get; set; }
    }
}