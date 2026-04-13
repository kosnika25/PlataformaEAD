using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Plataforma_EAD.Models
{
    public class Usuario : IdentityUser
    {
        [Required]
        [Display(Name = "Nome Completo")]
        [StringLength(100)]
        public string NomeCompleto { get; set; } = string.Empty;
        
        [Display(Name = "Data de Cadastro")]
        public DateTime DataCadastro { get; set; } = DateTime.UtcNow;
        
        [Display(Name = "Último Acesso")]
        public DateTime? UltimoAcesso { get; set; }
        
        [Display(Name = "Ativo")]
        public bool Ativo { get; set; } = true;
        
        [Display(Name = "Foto de Perfil")]
        public string? FotoPerfil { get; set; }
    }
}