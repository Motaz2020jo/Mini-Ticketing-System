using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Identity.Client;
using System.Text.Json;
using TicketingSystem.Application.DTO.AccountDTO;
using TicketingSystem.Application.DTO.TicketDTO;
using TicketingSystem.Application.Interfaces;
using TicketingSystem.Infrastructure.Identity;

namespace TicketingSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsController : ControllerBase
    {
        private readonly ITicketService service;
        public TicketsController(ITicketService service)
        {
            this.service = service;
        }

        [HttpPost]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> CreateTicket([FromForm] CreateTicketDTO dto , IFormFile? attachment)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            string currentUserName = User.Identity?.Name ?? "UnknownUser";
            await service.CreateTicket(dto , currentUserName , attachment);
            return Ok(new
            {
                message = "Ticket Created Successfully"
            });
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllTickets()
        {
            var tickets = await service.ListTickets();
            return Ok(tickets);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetTicketById(int id)
        {
            var ticket = await service.GetTicketById(id);

            if (ticket == null)
                return NotFound("Ticket Not Found");
            return Ok(ticket);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateTicket(int id , [FromBody] EditTicketDTO dto)
        {
            if (id != dto.TicketId)
                return BadRequest("Ticket ID mismatch");
            var updated = await service.UpdateTicket(dto);

            if (!updated)
                return NotFound("Ticket Not Found");

            return Ok(new { message = "Ticket Updated Successfully" });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            var deleted = await service.DeleteTicket(id);
            if (!deleted)
                return NotFound("Ticket Not Found");
            return Ok(new { message = "Ticket Deleted Successfully" });
        }

        [HttpGet("Search")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SearchTickets([FromQuery] string? title,[FromQuery] int? status,[FromQuery] int? priority)
        {
            var tickets = await service.SearchOn(title, status, priority);
            return Ok(tickets);
        }

        [HttpGet("Search/User")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> SearchTicketsByUser([FromQuery] string? title,[FromQuery] int? status,[FromQuery] int? priority,[FromQuery] string username)
        {
            var tickets = await service.SearchOnByUser(title, status, priority, username);
            return Ok(tickets);
        }

        [HttpGet("Details/{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetTicketDetailsById(int id)
        {
            var ticket = await service.GetTicketDetailsById(id);
            if (ticket == null)
                return NotFound("Ticket Not Found");
            return Ok(ticket);
        }

        [HttpGet("Paged")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetTicketsPaged([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string? sortBy = null, [FromQuery] bool ascending = true)
        {
            var pageResult = await service.ListTicketsPaged(pageNumber, pageSize, sortBy, ascending);


            var metaData = new
            {
                pageResult.TotalPages,
                pageResult.PageNumber,
                pageResult.PageSize,
                pageResult.HasNext,
                pageResult.HasPrevious,
            };
            Response.Headers.Add("X-Pagination", JsonSerializer.Serialize(metaData));
            return Ok(new {pageResult.Items,pageResult.TotalCount});
        }


        // ----- Admin search with pagination -----
        [HttpGet("Search/Admin")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SearchTicketsAdmin([FromQuery] string? title,[FromQuery] int? status,[FromQuery] int? priority,[FromQuery] int pageNumber = 1,[FromQuery] int pageSize = 10)
        {
            var pageResult = await service.SearchTicketsPagedAdmin(title, status, priority, pageNumber, pageSize);
            return Ok(new { pageResult.Items, pageResult.TotalCount });
        }

        // ----- User search with pagination (only their tickets) -----
        [HttpGet("Search/User/SearchPaged")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> SearchTicketsUser([FromQuery] string? title,[FromQuery] int? status,[FromQuery] int? priority,[FromQuery] int pageNumber = 1,[FromQuery] int pageSize = 10)
        {
            string username = User.Identity?.Name ?? throw new Exception("User not found");
            var pageResult = await service.SearchTicketsPagedUser(title, status, priority, username, pageNumber, pageSize);
            return Ok(new { pageResult.Items, pageResult.TotalCount });
        }

        [HttpGet("Dashboard/Stats")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var stats = await service.GetTicketStats();
            return Ok(stats);
        }
    }
}
