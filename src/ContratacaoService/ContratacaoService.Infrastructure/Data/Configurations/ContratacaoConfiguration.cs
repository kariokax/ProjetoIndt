using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ContratacaoService.Domain.Entities;

namespace ContratacaoService.Infrastructure.Data.Configurations;

public class ContratacaoConfiguration : IEntityTypeConfiguration<Contratacao>
{
    public void Configure(EntityTypeBuilder<Contratacao> builder)
    {
        builder.ToTable("Contratacoes");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.PropostaId)
            .IsRequired();

        builder.Property(c => c.DataContratacao)
            .IsRequired();

        builder.HasIndex(c => c.PropostaId)
            .IsUnique();
    }
}
