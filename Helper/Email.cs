using System.Net;
using System.Net.Mail;

namespace Cadastros_de_Contatos.Helper
{
    public class Email : IEmail
    {
        private readonly IConfiguration _configuracao;
        public Email(IConfiguration configuration)
        {
            _configuracao = configuration;
        }
     
        public bool Enviar(string email, string assunto, string mensagem)
        {
            try
            {
                // Buscando informações do appSetting
                string host = _configuracao.GetValue<string>("SMTP:Host");
                string display = _configuracao.GetValue<string>("SMTP:Nome");
                string userName = _configuracao.GetValue<string>("SMTP:UserName");
                string senha = _configuracao.GetValue<string>("SMTP:Senha");
                int porta = _configuracao.GetValue<int>("SMTP:Porta");

                MailMessage mail = new MailMessage()
                {
                    From = new MailAddress("felipemelo007silva@gmail.com", display)
                };

                // Estou especificando pra quem vou mandar o Email
                mail.To.Add(email);

                // especificar o assunto
                mail.Subject = assunto;

                // especificar o corpo do Email
                mail.Body = mensagem;

                // se aceita html
                mail.IsBodyHtml = true;

                mail.Priority = MailPriority.High;

                using (SmtpClient smtp = new SmtpClient(host, porta))
                {
                    smtp.Credentials = new NetworkCredential(userName, senha);
                    smtp.EnableSsl = true;
                    smtp.Send(mail);
                    return true;
                }


            }
            catch(Exception ex)
            {
                Console.WriteLine($"Erro {ex.Message}");
                // Gravar log de erro ao enviar Email
                return false;
            }
        }
    }
}
