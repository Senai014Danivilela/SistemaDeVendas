namespace SistemaDeVendas.Models
{
    public class PedidoModel
    {
        public int Id { get; set; }
        public string EnderecoEntrega { get; set; }
        public string Status { get; set; }
        public string MetodoPagamento { get; set; }

        // Relacionamento N:1
        public int UsuarioId { get; set; }
        public UsuarioModel Usuario { get; set; }

        // Relacionamento N:N (EF cria a tabela PedidoProduto automaticamente)
        public ICollection<ProdutoModel> Produtos { get; set; }

        public ICollection<PedidoProdutoModel> PedidoProdutos { get; set; }  // ⬅ necessário
    }
}
