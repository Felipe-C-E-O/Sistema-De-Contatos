using Cadastros_de_Contatos.Helper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace Cadastros_de_Contatos.Models
{
    public class UsuarioModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Obrigatório")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "Obrigatório")]
        public string Senha { get; set; }

        [Required(ErrorMessage = "Obrigatório")]
        public string Login { get; set;  }

        [Required(ErrorMessage = "Obrigatório")]
        public string Email { get; set; }
        public PerfilEnum Perfil { get; set; }
        public DateTime DataCadastro { get; set; }
        
        public DateTime? DataUltimaAlteracao { get; set; }

        public bool SenhaValida(string senha)
        {
            
            return Senha == senha.GerarHash();
        }
        public void SetSenhaHash()
        {
            Senha = Senha.GerarHash();
        }
        public void SetNovaSenha(string novaSenha)
        {
            Senha = novaSenha.GerarHash();
        }
        public string GerarNovaSenha()
        {
            // Gerando um numero aleatorio e pegando oito digito
            string novaSenha = Guid.NewGuid().ToString().Substring(0, 8);
            Senha = novaSenha.GerarHash();
            return novaSenha;
        }
        [ValidateNever]
        public virtual List<ContatoModel> Contatos { get; set; }
    }

    public enum PerfilEnum
    {
        Padrao,
        Adm
    }
}
