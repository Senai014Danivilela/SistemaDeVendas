namespace SistemaDeVendas.Models
{
    public class UsuarioModel
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }
        public DateOnly DataNascimento { get; set; }

        // Relacionamento 1:N
        public List<PedidoModel> Pedidos { get; set; } = new();
    }

}
