using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plataforma_EAD.Models
{
    public class Aluno
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "O nome do aluno é obrigatório")]
        [Display(Name = "Nome")]
        public string Nome { get; set; } = string.Empty;
        
        [EmailAddress(ErrorMessage = "Formato de e-mail inválido")]
        [Display(Name = "E-mail")]
        public string? Email { get; set; }
        
        [Display(Name = "Telefone")]
        public string? Telefone { get; set; }
        
        // Relacionamento com Matrículas
        public ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
    }
}