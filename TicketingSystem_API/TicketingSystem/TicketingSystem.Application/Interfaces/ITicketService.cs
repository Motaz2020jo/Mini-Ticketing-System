using System;
using System.Collections.Generic;
using System.Text;
using TicketingSystem.Application.DTO.TicketDTO;
using Microsoft.AspNetCore.Http;
using TicketingSystem.Application.Common;

namespace TicketingSystem.Application.Interfaces
{
    public interface ITicketService
    {
        Task<List<DisplayTicketDTO>> ListTickets();
        Task<List<DisplayTicketDTO>> ListTicketsByUser(string username);
        Task<EditTicketDTO?> GetTicketById(int id);
        Task<TicketsDetailsDTO?> GetTicketDetailsById(int id);
        Task CreateTicket(CreateTicketDTO ticket, string createdBy, IFormFile? attachment);
        Task<bool> UpdateTicket(EditTicketDTO ticket);
        Task<bool> DeleteTicket(int ticketId);
        Task<List<DisplayTicketDTO>> SearchOn(string? title, int? status, int? priority);
        Task<List<DisplayTicketDTO>> SearchOnByUser(string? title, int? status, int? priority, string username);
        public Task<PageResult<DisplayTicketDTO>> ListTicketsPaged(int pageNumber, int pageSize, string? sortBy, bool ascending = true);
        Task<PageResult<DisplayTicketDTO>> SearchTicketsPagedAdmin(string? title, int? status, int? priority, int pageNumber, int pageSize);
        Task<PageResult<DisplayTicketDTO>> SearchTicketsPagedUser(string? title, int? status, int? priority, string username, int pageNumber, int pageSize);
        public Task<Dictionary<string, int>> GetTicketStats();
    }
}
