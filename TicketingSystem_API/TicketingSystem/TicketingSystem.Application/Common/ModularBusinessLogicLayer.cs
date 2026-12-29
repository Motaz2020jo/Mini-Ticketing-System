using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using TicketingSystem.Application.Interfaces;
using TicketingSystem.Application.Mapping;
using TicketingSystem.Application.Service;

namespace TicketingSystem.Application.Common
{
    public static class ModularBusienessLogicLayer
    {
        public static IServiceCollection AddBusienessInBLL(this IServiceCollection services)
        {
            //services.AddScoped<ITicketService, TicketService>();
            services.AddAutoMapper(x => x.AddProfile(new TicketProfile()));
            return services;
        }
    }
}
