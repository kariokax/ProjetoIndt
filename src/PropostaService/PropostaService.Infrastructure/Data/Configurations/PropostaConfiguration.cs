using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PropostaService.Domain.Entities;

namespace PropostaService.Infrastructure.Data.Configurations;

public class PropostaConfiguration : IEntityTypeConfiguration<Proposta>
{
    public void Configure(EntityTypeBuilder<Proposta> builder)
    {
        builder.ToTable("Propostas");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();
        builder.Property(p => p.CriadaEm).IsRequired();
        builder.Property(p => p.ClienteDocumento)
            .HasMaxLength(100)
            .IsRequired();
        builder.Property(p => p.Premio)
            .HasColumnType("numeric(18,2)")
            .IsRequired();

        builder.HasIndex(p => p.ClienteDocumento);
    }
}
