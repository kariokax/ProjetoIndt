using System.Linq;
using ContratacaoService.Application.Common;
using ContratacaoService.Application.DTOs;
using ContratacaoService.Application.Ports;
using ContratacaoService.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ContratacaoService.Tests.Integration;

public class ContratacaoApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            var dbName = $"ContratacaoTests_{Guid.NewGuid()}";

            var dbContextDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(ContratacaoDbContext));
            if (dbContextDescriptor is not null)
            {
                services.Remove(dbContextDescriptor);
            }

            var optionsDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<ContratacaoDbContext>));
            if (optionsDescriptor is not null)
            {
                services.Remove(optionsDescriptor);
            }

            services.AddDbContext<ContratacaoDbContext>(options =>
            {
                options.UseInMemoryDatabase(dbName);
            });

            var gatewayDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IPropostaGateway));
            if (gatewayDescriptor is not null)
            {
                services.Remove(gatewayDescriptor);
            }

            services.AddSingleton<IPropostaGateway, FakePropostaGateway>();
        });
    }

    private class FakePropostaGateway : IPropostaGateway
    {
        public Task<Result<PropostaStatusResponse>> ObterStatusAsync(Guid propostaId, CancellationToken cancellationToken)
        {
            var response = new PropostaStatusResponse(propostaId, "Aprovada");
            return Task.FromResult(Result<PropostaStatusResponse>.Ok(response));
        }
    }
}
