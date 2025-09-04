using API_RH_DIGITAL.Models.Classes;
using API_RH_DIGITAL.Models.Mappings;
using Microsoft.EntityFrameworkCore;


namespace API_RH_DIGITAL.Models.Contexto
{
    public class AppDbContext : DbContext
    {

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Empresa> Empresas { get; set; }
        public DbSet<Funcionario> Funcionarios { get; set; }
        public DbSet<RegistroPonto> RegistrosPonto { get; set; }
        public DbSet<Pessoa> Pessoas { get; set; }


        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UsuarioMapping());
            modelBuilder.ApplyConfiguration(new EmpresaMapping());
            modelBuilder.ApplyConfiguration(new FuncionarioMapping());
            modelBuilder.ApplyConfiguration(new RegistroPontoMapping());
            modelBuilder.ApplyConfiguration(new PessoaMapping());
            base.OnModelCreating(modelBuilder);

        }
    }
}
