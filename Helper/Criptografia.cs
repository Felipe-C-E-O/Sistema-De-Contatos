using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text;

namespace Cadastros_de_Contatos.Helper
{
    public static class Criptografia
    {
        // Metodo para Gerar senha Criptografada
        public static string GerarHash(this string valor)
        {
            var hash = SHA1.Create();
            var encondig = new ASCIIEncoding();
            var array = encondig.GetBytes(valor);
            array = hash.ComputeHash(array);

            var strHexa = new StringBuilder();

            foreach(var item in array)
            {
                strHexa.Append(item.ToString("x2"));
            }

            return strHexa.ToString();
        }
    }
}
