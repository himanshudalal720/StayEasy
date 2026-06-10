using BookingService.Application.Interfaces;
using BookingService.Infrastructure.Data;
using BookingService.Infrastructure.Payment;
using BookingService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Messaging;

namespace BookingService.Infrastructure.Extensions;

public static class BookingInfrastructureExtensions
{
    public static IServiceCollection AddBookingInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<BookingDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<ICartRepository, CartRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<IRazorpayService, RazorpayService>();
        services.AddRabbitMqMessaging();

        return services;
    }
}
