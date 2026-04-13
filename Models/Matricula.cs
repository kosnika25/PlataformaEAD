using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plataforma_EAD.Models
{
    public enum StatusMatricula
    {
        Ativo,
        Concluido,
        Cancelado
    }
    
    public class Matricula
    {
        public int AlunoId { get; set; }
        public Aluno? Aluno { get; set; }
        
        public int CursoId { get; set; }
        public Curso? Curso { get; set; }
        
        [DataType(DataType.DateTime)]
        [Display(Name = "Data da Matrícula")]
        public DateTime Data { get; set; } = DateTime.UtcNow;
        
        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Preço Pago")]
        [DisplayFormat(DataFormatString = "{0:C2}")]
        [Range(0, double.MaxValue, ErrorMessage = "O preço pago deve ser maior ou igual a zero")]
        public decimal PrecoPago { get; set; }
        
        [Display(Name = "Status")]
        public StatusMatricula Status { get; set; } = StatusMatricula.Ativo;
        
        [Display(Name = "Progresso")]
        [Range(0, 100, ErrorMessage = "O progresso deve estar entre 0 e 100")]
        public int Progresso { get; set; }
        
        [Display(Name = "Nota Final")]
        [Range(0, 10, ErrorMessage = "A nota final deve estar entre 0 e 10")]
        public decimal? NotaFinal { get; set; }
    }
}