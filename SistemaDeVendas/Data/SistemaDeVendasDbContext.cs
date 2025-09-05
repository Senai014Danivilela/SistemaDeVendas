using Microsoft.EntityFrameworkCore;
using SistemaDeVendas.Models;
using SistemaDeVendas.Data.Map;

namespace SistemaDeVendas.Data
{
    public class SistemaDeVendasDbContext : DbContext
    {
        public SistemaDeVendasDbContext(DbContextOptions<SistemaDeVendasDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<UsuarioModel> Usuarios { get; set; }
        public DbSet<ProdutoModel> Produtos { get; set; }
        public DbSet<PedidoModel> Pedidos { get; set; }
        public DbSet<PedidoProdutoModel> PedidoProdutos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Mapas de configuração
            modelBuilder.ApplyConfiguration(new UsuarioMap());
            modelBuilder.ApplyConfiguration(new ProdutoMap());
            modelBuilder.ApplyConfiguration(new PedidoMap());
            modelBuilder.ApplyConfiguration(new PedidoProdutoMap());
        }
    }
}
