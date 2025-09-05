using SistemaDeVendas.Models;

namespace SistemaDeVendas.Models
{
    public class ProdutoModel
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal PrecoUnitario { get; set; }

        public int PedidoId { get; set; }
        public PedidoModel Pedido { get; set; }

        public ICollection<PedidoProdutoModel> PedidoProdutos { get; set; }  // ⬅ necessário
        public ICollection<CategoriaModel> Categorias { get; set; } = new List<CategoriaModel>();
    }

}
