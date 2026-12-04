using Cadastros_de_Contatos.Data.Map;
using Cadastros_de_Contatos.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace Cadastros_de_Contatos.Data
{
    public class BancoContext : DbContext
    {
       
        public BancoContext(DbContextOptions<BancoContext> options) : base (options)
        {
            
        }

        public DbSet<ContatoModel> Contatos { get; set; }
        public DbSet<UsuarioModel> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new ContatoMap());
            base.OnModelCreating(modelBuilder);
            
        }
    }
}
