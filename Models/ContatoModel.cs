using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace Cadastros_de_Contatos.Models
{
    public class ContatoModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Obrigatório")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "Obrigatorio")]
        [EmailAddress(ErrorMessage ="O e-mail informado não é valido")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Obrigatorio")]
        [Phone(ErrorMessage = "O numero de telefone não é valido")]
        public string Telefone { get; set; }

        public int? UsuarioId { get; set; }

        [ValidateNever]
        public UsuarioModel Usuario { get; set; }
        // Aqui vai ter uma chave estrangeira vinculando a UsuarioModel ID
        // asim toda vez que for adicionado um contato vamos vincular ele ao usuario logado

    }
}
