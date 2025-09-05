using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaDeVendas.Models;

namespace SistemaDeVendas.Data.Map
{
    public class PedidoMap : IEntityTypeConfiguration<PedidoModel>
    {
        public void Configure(EntityTypeBuilder<PedidoModel> builder)
        {
            builder.ToTable("Pedidos");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Status)
                .IsRequired();

            // Relacionamento: 1 Pedido pertence a 1 Usuário
            builder.HasOne(p => p.Usuario)
                   .WithMany(u => u.Pedidos)
                   .HasForeignKey(p => p.UsuarioId);


            builder.HasMany(p => p.Produtos)
                   .WithOne(pp => pp.Pedido)
                   .HasForeignKey(pp => pp.PedidoId);
        }
    }
}
