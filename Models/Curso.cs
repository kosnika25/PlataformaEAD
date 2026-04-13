using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plataforma_EAD.Models
{
    public class Curso
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "O título do curso é obrigatório")]
        [Display(Name = "Título")]
        public string Titulo { get; set; } = string.Empty;
        
        [Display(Name = "Descrição")]
        public string? Descricao { get; set; }
        
        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Preço Base")]
        [DisplayFormat(DataFormatString = "{0:C2}")]
        public decimal PrecoBase { get; set; }
        
        [Display(Name = "Carga Horária")]
        [Range(1, int.MaxValue, ErrorMessage = "A carga horária deve ser maior que zero")]
        public int CargaHoraria { get; set; }
        
        // Relacionamento com Matrículas
        public ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
    }
}