using System;
using System.Collections.Generic;
using System.Text;
using TicketingSystem.Application.Common;
using TicketingSystem.Application.DTO.TicketDTO;
using TicketingSystem.DataAccess.Entity;


namespace TicketingSystem.Application.Repository_Abstraction
{
    public interface ITicketRepository
    {
        Task AddTicket(Ticket ticket);
        Task UpdateTicket(Ticket ticket);
        Task DeleteTicket(int id);

        Task<IEnumerable<Ticket>> GetAllTickets();
        Task<Ticket?> GetTicketById(int id);
        Task<List<Ticket>> GetTicketsByUser(string username);
        Task<Ticket?> TicketDetailsById(int id);
        Task<List<Ticket>> SearchOnTicket(string? title, int? status, int? priority, string? username = null);
        public Task<PageResult<Ticket>> GetTicketsPaged(int pageNumber, int pageSize, string? sortBy, bool ascending = true);
        IQueryable<Ticket> GetAll();
        Task<PageResult<DisplayTicketDTO>> GetPaged(IQueryable<Ticket> query, int pageNumber, int pageSize);
        public Task<Dictionary<string, int>> GetTicketStatistics();
    }
}
