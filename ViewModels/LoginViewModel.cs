using System.ComponentModel.DataAnnotations;
namespace petmatch_mvc.ViewModels;
public class LoginViewModel
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, DataType(DataType.Password)] public string Senha { get; set; } = "";
}
