using System.ComponentModel.DataAnnotations;

namespace Plataforma_EAD.ViewModels
{
    public class PerfilViewModel
    {
        [Required(ErrorMessage = "O nome completo é obrigatório")]
        [Display(Name = "Nome Completo")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres")]
        public string NomeCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "O e-mail é obrigatório")]
        [EmailAddress(ErrorMessage = "E-mail inválido")]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Telefone inválido")]
        [Display(Name = "Telefone")]
        public string? Telefone { get; set; }

        [Display(Name = "Foto de Perfil")]
        public string? FotoPerfil { get; set; }

        [Display(Name = "Data de Cadastro")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Último Acesso")]
        public DateTime? UltimoAcesso { get; set; }
    }

    public class AlterarSenhaViewModel
    {
        [Required(ErrorMessage = "A senha atual é obrigatória")]
        [DataType(DataType.Password)]
        [Display(Name = "Senha Atual")]
        public string SenhaAtual { get; set; } = string.Empty;

        [Required(ErrorMessage = "A nova senha é obrigatória")]
        [StringLength(100, ErrorMessage = "A senha deve ter entre {2} e {1} caracteres", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Nova Senha")]
        public string NovaSenha { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirmar Nova Senha")]
        [Compare("NovaSenha", ErrorMessage = "As senhas não conferem")]
        public string ConfirmarSenha { get; set; } = string.Empty;
    }

    public class ConfiguracoesViewModel
    {
        [Display(Name = "Receber notificações por e-mail")]
        public bool NotificacoesEmail { get; set; } = true;

        [Display(Name = "Receber newsletter")]
        public bool Newsletter { get; set; } = true;

        [Display(Name = "Perfil público")]
        public bool PerfilPublico { get; set; } = false;

        [Display(Name = "Tema")]
        public string Tema { get; set; } = "auto";

        [Display(Name = "Idioma")]
        public string Idioma { get; set; } = "pt-BR";
    }

    public class ExcluirContaViewModel
    {
        [Required(ErrorMessage = "A senha é obrigatória para excluir a conta")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirme sua senha")]
        public string Senha { get; set; } = string.Empty;

        [Required(ErrorMessage = "Você deve confirmar a exclusão")]
        [Display(Name = "Eu entendo que esta ação é irreversível")]
        public bool ConfirmarExclusao { get; set; }
    }
}
