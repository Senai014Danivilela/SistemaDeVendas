using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaDeVendas.Models;

namespace SistemaDeVendas.Data.Map
{
    public class PedidoProdutoMap : IEntityTypeConfiguration<PedidoProdutoModel>
    {
        public void Configure(EntityTypeBuilder<PedidoProdutoModel> builder)
        {
            builder.ToTable("PedidoProdutos");

            builder.HasKey(p => p.Id);
            builder.HasOne(p => p.Pedido);
            builder.Property(p => p.PedidoId);
            builder.HasOne(p => p.Produto);
            builder.Property(p => p.ProdutoId);

        }
    }
}
