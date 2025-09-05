using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaDeVendas.Models;

namespace SistemaDeVendas.Data.Map
{
    public class ProdutoMap : IEntityTypeConfiguration<ProdutoModel>
    {
        public void Configure(EntityTypeBuilder<ProdutoModel> builder)
        {
            builder.ToTable("Produtos");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Nome)
                .IsRequired()
                .HasMaxLength(120);

            builder.Property(p => p.PrecoUnitario)
                .HasColumnType("decimal(18,2)");

            builder.HasMany(p => p.Categorias)
       .WithMany(c => c.Produtos)
       .UsingEntity(j => j.ToTable("ProdutoCategoria"));
        }
    }

}
