using ContratacaoService.Application.Ports;
using ContratacaoService.Infrastructure.Data;
using ContratacaoService.Infrastructure.Gateways;
using ContratacaoService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ContratacaoService.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddContratacaoInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("ConnectionStrings:Default não configurada.");

        services.AddDbContext<ContratacaoDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IContratacaoRepository, EfContratacaoRepository>();
        services.AddHttpClient<IPropostaGateway, HttpPropostaGateway>();

        return services;
    }
}
