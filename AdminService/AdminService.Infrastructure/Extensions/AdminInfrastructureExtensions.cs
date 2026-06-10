using AdminService.Application.Interfaces;
using AdminService.Infrastructure.Consumers;
using AdminService.Infrastructure.Data;
using AdminService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Messaging;

namespace AdminService.Infrastructure.Extensions;

public static class AdminInfrastructureExtensions
{
    public static IServiceCollection AddAdminInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AdminDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IAdminRepository, AdminRepository>();
        services.AddRabbitMqMessaging();
        services.AddHostedService<BookingEventConsumer>();

        return services;
    }
}
