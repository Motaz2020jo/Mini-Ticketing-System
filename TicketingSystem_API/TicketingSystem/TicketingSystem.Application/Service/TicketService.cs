using AutoMapper;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;
using TicketingSystem.Application.Common;
using TicketingSystem.Application.DTO.TicketDTO;
using TicketingSystem.Application.Helper;
using TicketingSystem.Application.Interfaces;
using TicketingSystem.Application.Repository_Abstraction;
using TicketingSystem.DataAccess.Entity;
using TicketingSystem.DataAccess.Enum;

namespace TicketingSystem.Application.Service
{
    public class TicketService : ITicketService
    {
        private readonly ITicketRepository repo;
        private readonly IMapper mapper;
        public TicketService(ITicketRepository repo , IMapper mapper)
        {
            this.repo = repo;
            this.mapper = mapper;
        }

        public async Task CreateTicket(CreateTicketDTO ticket, string createdBy, IFormFile? attachment)
        {
            if(string.IsNullOrWhiteSpace(ticket.Title))
                throw new ArgumentException("Title is required");
            if(string.IsNullOrWhiteSpace(ticket.Description))
                throw new ArgumentException("Description is required");

            var ticketEntity = mapper.Map<Ticket>(ticket);
            ticketEntity.CreatedBy = createdBy;
            ticketEntity.CreatedDate = DateTime.UtcNow;
            if (attachment != null)
            {
                try
                {
                    ticketEntity.AttachmentPath = await TicketAttachmentHelper.UploadAttachmentAsync("Files", attachment);
                }
                catch
                {
                    throw new Exception("Failed to upload attachment.");
                }
            }
            await repo.AddTicket(ticketEntity);
        }

        public async Task<bool> DeleteTicket(int ticketId)
        {
            if (ticketId <= 0)
                throw new ArgumentException("Invalid ticket ID");

            var ticket = await repo.GetTicketById(ticketId);
            if(ticket == null)
                throw new KeyNotFoundException("Ticket not found");
            await repo.DeleteTicket(ticketId);
            return true;
        }

        public async Task<EditTicketDTO?> GetTicketById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid ticket ID");

            var ticketEntity = await repo.GetTicketById(id);
            if( ticketEntity == null)
                return null;
            var ticketDTO = mapper.Map<EditTicketDTO>(ticketEntity);
            return ticketDTO;
        }

        public async Task<TicketsDetailsDTO?> GetTicketDetailsById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid ticket ID");
            var ticketEntity = await repo.TicketDetailsById(id);
            if (ticketEntity == null) 
                return null;
            return mapper.Map<TicketsDetailsDTO>(ticketEntity);
        }

        public async Task<List<DisplayTicketDTO>> ListTickets()
        {
            var tickets = await repo.GetAllTickets();
            var ticketListDTO = new List<DisplayTicketDTO>();
            if(tickets == null || !tickets.Any())
                return new List<DisplayTicketDTO>();

            ticketListDTO = mapper.Map<List<DisplayTicketDTO>>(tickets);
            return ticketListDTO;
        }

        public async Task<List<DisplayTicketDTO>> ListTicketsByUser(string username)
        {
            if(string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username is required");

            var tickets = await repo.GetTicketsByUser(username);
            return mapper.Map<List<DisplayTicketDTO>>(tickets);
        }

        public async Task<bool> UpdateTicket(EditTicketDTO ticket)
        {
            var ticketToUpdate = await repo.GetTicketById(ticket.TicketId);
            if(ticketToUpdate == null)
                return false;
            mapper.Map(ticket, ticketToUpdate);
            await repo.UpdateTicket(ticketToUpdate);
            return true;
        }

        public async Task<List<DisplayTicketDTO>> SearchOn(string? title, int? status, int? priority)
        {
            if (!string.IsNullOrWhiteSpace(title))
                title = title.Trim();

            if (status.HasValue && !Enum.IsDefined(typeof(Status), status.Value))
                throw new ArgumentException("Invalid status value");

            if (priority.HasValue && !Enum.IsDefined(typeof(Priority), priority.Value))
                throw new ArgumentException("Invalid priority value");

            var tickets = await repo.SearchOnTicket(title, status, priority);
            return mapper.Map<List<DisplayTicketDTO>>(tickets);
        }

        public async Task<List<DisplayTicketDTO>> SearchOnByUser(string? title, int? status, int? priority, string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username is required");

            var tickets = await repo.SearchOnTicket(title, status, priority, username);

            return mapper.Map<List<DisplayTicketDTO>>(tickets);
        }

        public async Task<PageResult<DisplayTicketDTO>> ListTicketsPaged(int pageNumber, int pageSize, string? sortBy, bool ascending = true)
        {
            var results = await repo.GetTicketsPaged(pageNumber, pageSize, sortBy, ascending);
            return new PageResult<DisplayTicketDTO> 
            {
                Items=mapper.Map<List<DisplayTicketDTO>>(results.Items),
                PageNumber = results.PageNumber,
                PageSize=results.PageSize,
                TotalCount=results.TotalCount,
            };
        }


        public async Task<PageResult<DisplayTicketDTO>> SearchTicketsPagedAdmin(string? title, int? status, int? priority, int pageNumber, int pageSize)
        {
            var query = repo.GetAll(); // IQueryable<Ticket>

            if (!string.IsNullOrEmpty(title))
                query = query.Where(t => t.Title.Contains(title));

            if (status.HasValue)
                query = query.Where(t => (int)t.TicketStatus == status.Value);

            if (priority.HasValue)
                query = query.Where(t => (int)t.TicketPriority == priority.Value);

            return await repo.GetPaged(query, pageNumber, pageSize);
        }

        public async Task<PageResult<DisplayTicketDTO>> SearchTicketsPagedUser(string? title, int? status, int? priority, string username, int pageNumber, int pageSize)
        {
            var query = repo.GetAll().Where(t => t.CreatedBy == username);

            if (!string.IsNullOrEmpty(title))
                query = query.Where(t => t.Title.Contains(title));

            if (status.HasValue)
                query = query.Where(t => (int)t.TicketStatus == status.Value);

            if (priority.HasValue)
                query = query.Where(t => (int)t.TicketPriority == priority.Value);

            return await repo.GetPaged(query, pageNumber, pageSize);
        }

        public async Task<Dictionary<string, int>> GetTicketStats()
        {
            return await repo.GetTicketStatistics();
        }
    }
}