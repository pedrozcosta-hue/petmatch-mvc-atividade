using System.ComponentModel.DataAnnotations;

namespace petmatch_mvc.ViewModels;

public class CadastroViewModel
{
    [Required, StringLength(100)] public string Nome { get; set; } = "";
    [Required, EmailAddress, StringLength(150)] public string Email { get; set; } = "";
    [Required, MinLength(6), DataType(DataType.Password)] public string Senha { get; set; } = "";
    [Required, Compare(nameof(Senha)), DataType(DataType.Password), Display(Name = "Confirmar senha")] public string ConfirmarSenha { get; set; } = "";
}
