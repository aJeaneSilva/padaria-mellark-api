namespace PadariaMellark.DTOs
{
    public class ProdutoDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Sabor { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public int Estoque { get; set; }
        public string ReferenciaDistrito { get; set; } = string.Empty;
        public bool Ativo { get; set; } = true;
        public int CategoriaId { get; set; }
        public string? CategoriaNome { get; set; }

    }
}
