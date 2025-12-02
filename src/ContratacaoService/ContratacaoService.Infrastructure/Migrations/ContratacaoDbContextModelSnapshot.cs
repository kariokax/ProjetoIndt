using System;
using ContratacaoService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable

namespace ContratacaoService.Infrastructure.Migrations
{
    [DbContext(typeof(ContratacaoDbContext))]
    partial class ContratacaoDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "8.0.6")
                .HasAnnotation("Relational:MaxIdentifierLength", 63);

            modelBuilder.Entity("ContratacaoService.Domain.Entities.Contratacao", b =>
            {
                b.Property<Guid>("Id")
                    .HasColumnType("uuid");

                b.Property<DateTime>("DataContratacao")
                    .HasColumnType("timestamp with time zone");

                b.Property<Guid>("PropostaId")
                    .HasColumnType("uuid");

                b.HasKey("Id");

                b.HasIndex("PropostaId")
                    .IsUnique();

                b.ToTable("Contratacoes");
            });
#pragma warning restore 612, 618
        }
    }
}
