using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using TicketingSystem.Application.DTO.TicketDTO;
using TicketingSystem.DataAccess.Entity;

namespace TicketingSystem.Application.Mapping
{
    public class TicketProfile : Profile
    {
        public TicketProfile()
        {
            // DTO → Entity
            CreateMap<CreateTicketDTO, Ticket>();
            CreateMap<EditTicketDTO, Ticket>();

            // Entity → DTO
            CreateMap<Ticket, DisplayTicketDTO>();
            CreateMap<Ticket, TicketsDetailsDTO>();
            CreateMap<Ticket, EditTicketDTO>();
        }
    }
}
