using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PropostaService.Infrastructure.Data;

namespace PropostaService.Tests.Integration;

public class PropostaApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            var dbName = $"PropostaTests_{Guid.NewGuid()}";

            var dbContextDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(PropostaDbContext));
            if (dbContextDescriptor is not null)
            {
                services.Remove(dbContextDescriptor);
            }

            var optionsDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<PropostaDbContext>));
            if (optionsDescriptor is not null)
            {
                services.Remove(optionsDescriptor);
            }

            services.AddDbContext<PropostaDbContext>(options =>
            {
                options.UseInMemoryDatabase(dbName);
            });
        });
    }
}
