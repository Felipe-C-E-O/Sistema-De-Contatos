using System.ComponentModel.DataAnnotations;

namespace Cadastros_de_Contatos.Models
{
    public class AlterarSenhaModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Digite a senha atual do usuário")]
        public string SenhaAtual { get; set; }
        [Required(ErrorMessage = "Digite a nova senha do usuário")]
        public string NovaSenha { get; set; }
        [Compare("NovaSenha",ErrorMessage = "Senha não confere com a nova senha")]
        [Required(ErrorMessage = "Confirme a nova senha do usuário")]
        public string  ConfirmarNovaSenha { get; set; } 
    }
}
