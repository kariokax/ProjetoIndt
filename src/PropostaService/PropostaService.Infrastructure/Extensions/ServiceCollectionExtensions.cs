using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PropostaService.Application.Ports;
using PropostaService.Infrastructure.Data;
using PropostaService.Infrastructure.Repositories;

namespace PropostaService.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPropostaInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("ConnectionStrings:Default não configurada.");

        services.AddDbContext<PropostaDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IPropostaRepository, EfPropostaRepository>();

        return services;
    }
}
