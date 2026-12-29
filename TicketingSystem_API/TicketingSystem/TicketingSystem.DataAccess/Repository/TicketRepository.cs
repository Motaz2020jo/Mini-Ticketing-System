using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TicketingSystem.Application.Common;
using TicketingSystem.Application.DTO.TicketDTO;
using TicketingSystem.Application.Repository_Abstraction;
using TicketingSystem.DataAccess.Database;
using TicketingSystem.DataAccess.Entity;
using TicketingSystem.DataAccess.Enum;


namespace TicketingSystem.DataAccess.Repository
{
    public class TicketRepository: ITicketRepository
    {
        private readonly TicketingSystemDbContext database;
        public TicketRepository(TicketingSystemDbContext database)
        {
            this.database = database;
        }

        public async Task AddTicket(Ticket ticket)
        {
            await database.Tickets.AddAsync(ticket);
            await database.SaveChangesAsync();
        }

        public async Task DeleteTicket(int id)
        {
            var ticket = await database.Tickets.FindAsync(id);
            if(ticket == null)
                return;
            database.Tickets.Remove(ticket);
            await database.SaveChangesAsync();
        }

        public async Task<IEnumerable<Ticket>> GetAllTickets()
        {
            return await database.Tickets.AsNoTracking().ToListAsync();
        }

        public async Task<Ticket?> GetTicketById(int id)
        {
            var ticket = await database.Tickets.FindAsync(id);
            return ticket;
        }

        public async Task<List<Ticket>> GetTicketsByUser(string username)
        {
            return await database.Tickets.Where(user => user.CreatedBy == username).ToListAsync();
        }

        public async Task UpdateTicket(Ticket ticket)
        {
            database.Tickets.Update(ticket);
            await database.SaveChangesAsync();
        }

        public async Task<Ticket?> TicketDetailsById(int id)
        {
            var ticket = await database.Tickets.SingleOrDefaultAsync(t => t.TicketId == id);
            return ticket;
        }

        public async Task<List<Ticket>> SearchOnTicket(string? title, int? status, int? priority, string? username = null)
        {
            var query = database.Tickets.AsQueryable();

            if (!string.IsNullOrEmpty(title))
            {
                query = query.Where(t => t.Title.Contains(title));
            }
            if (status != null)
            {
                query = query.Where(t => t.TicketStatus == (Status)status);
            }
            if (priority != null)
            {
                query = query.Where(t => t.TicketPriority == (Priority)priority);
            }
            if (!string.IsNullOrEmpty(username))
            {
                query = query.Where(t => t.CreatedBy == username);
            }

            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<PageResult<Ticket>> GetTicketsPaged(int pageNumber, int pageSize, string? sortBy, bool ascending = true)
        {
            var query = database.Tickets.AsQueryable();

            
            if (!string.IsNullOrEmpty(sortBy))
            {
                query = sortBy.ToLower() switch
                {
                    "title" => ascending ? query.OrderBy(t => t.Title) : query.OrderByDescending(t => t.Title),
                    "priority" => ascending ? query.OrderBy(t => t.TicketPriority) : query.OrderByDescending(t => t.TicketPriority),
                    "status" => ascending ? query.OrderBy(t => t.TicketStatus) : query.OrderByDescending(t => t.TicketStatus),
                    "createddate" => ascending ? query.OrderBy(t => t.CreatedDate) : query.OrderByDescending(t => t.CreatedDate),
                    _ => query
                };
            }

            var totalCount = await query.CountAsync();

            var items = await query.Skip((pageNumber - 1) * pageSize)
                              .Take(pageSize)
                              .AsNoTracking()
                              .ToListAsync();
            return new PageResult<Ticket> 
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
            };
        }

        public IQueryable<Ticket> GetAll()
        {
            return database.Tickets.AsNoTracking();
        }

        public async Task<PageResult<DisplayTicketDTO>> GetPaged(
            IQueryable<Ticket> query, int pageNumber, int pageSize)
        {
            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new DisplayTicketDTO
                {
                    TicketId = t.TicketId,
                    Title = t.Title,
                    TicketPriority = t.TicketPriority,
                    TicketStatus = t.TicketStatus,
                    CreatedBy = t.CreatedBy,
                    CreatedDate = t.CreatedDate,
                    AttachmentPath = t.AttachmentPath
                })
                .ToListAsync();

            return new PageResult<DisplayTicketDTO>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
            };
        }

        public async Task<Dictionary<string, int>> GetTicketStatistics()
        {
            var stats = new Dictionary<string, int>
            {
                { "TotalOpenTickets", await database.Tickets.CountAsync(t => t.TicketStatus == Status.Open) },
                { "TotalInprogressTickets", await database.Tickets.CountAsync(t => t.TicketStatus == Status.InProgress) },
                { "TotalCloseTickets", await database.Tickets.CountAsync(t => t.TicketStatus == Status.Close) }
            };
            return stats;
        }
    }
}
