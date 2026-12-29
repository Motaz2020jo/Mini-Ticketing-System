using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TicketingSystem.DataAccess.Entity;
using TicketingSystem.Infrastructure.Identity;

namespace TicketingSystem.DataAccess.Database
{
    public class TicketingSystemDbContext : IdentityDbContext<ApplicationUser>
    {
        public TicketingSystemDbContext(DbContextOptions<TicketingSystemDbContext> options) : base(options)
        {

        }

        public DbSet<Ticket> Tickets { get; set; }
    }
}
