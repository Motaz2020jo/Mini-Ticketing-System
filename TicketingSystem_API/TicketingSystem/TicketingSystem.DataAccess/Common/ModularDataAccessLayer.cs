using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using TicketingSystem.Application.Interfaces;
using TicketingSystem.Application.Repository_Abstraction;
using TicketingSystem.Application.Service;
using TicketingSystem.DataAccess.Repository;

namespace TicketingSystem.Infrastructure.Common
{
    public static class ModularBusienessLogicLayer
    {
        public static IServiceCollection AddBusienessInBLL(this IServiceCollection services)
        {
            services.AddScoped<ITicketRepository, TicketRepository>();
            return services;
        }
    }
}
