using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TicketingSystem.DataAccess.Entity;

namespace TicketingSystem.DataAccess.Configruation
{
    public class TicketConfig : IEntityTypeConfiguration<Ticket>
    {
        public void Configure(EntityTypeBuilder<Ticket> builder)
        {
            builder.HasKey(t => t.TicketId);
            builder.ToTable("Ticket").Property(t => t.Title).IsRequired();
            builder.ToTable("Ticket").Property(t => t.Description).IsRequired();
            builder.ToTable("Ticket").Property(t => t.TicketPriority).IsRequired();
        }
    }
}
