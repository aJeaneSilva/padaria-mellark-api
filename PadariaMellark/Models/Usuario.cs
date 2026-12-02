using System.ComponentModel.DataAnnotations.Schema;

namespace PadariaMellark.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string NomeUsuario { get; set; } = string.Empty;

        [Column("SenhaHash")]
        public string Senha { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

    }
}