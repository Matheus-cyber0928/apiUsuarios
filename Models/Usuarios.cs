using System.ComponentModel.DataAnnotations;

namespace apiUsuarios.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="Nome é um campo é obrigatório")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve possuir de 3 a 100 caracteres")]
        public string Nome { get; set; } = string.Empty;
        [Required(ErrorMessage ="Email é um campo obrigatório")]
        [EmailAddress(ErrorMessage = "Email é um campo obrigatório")]
        public string  Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "Senha é um campo obrigatório")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "A senha deve possuir de 100 a 13 caracteres")]
        public string   Senha { get; set; } = string.Empty;
        [Required(ErrorMessage = "CPF é um campo obrigatório")]
        [StringLength(11, MinimumLength = 3, ErrorMessage = "O CPF deve conter exatamente 11 caracteres.")]
        public string CPF { get; set; } = string.Empty;

        public DateTime DataCriacao { get; set; } = DateTime.Now;
    }
}
