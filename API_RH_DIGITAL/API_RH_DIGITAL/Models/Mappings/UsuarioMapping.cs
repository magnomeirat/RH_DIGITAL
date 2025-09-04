using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using API_RH_DIGITAL.Models.Classes;

namespace API_RH_DIGITAL.Models.Mappings
{
    public class UsuarioMapping : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("USERS");
            builder.HasKey(u => u.Id);
            builder.Property(u => u.Usuarioo).IsRequired().HasColumnName("USUARIO");
            builder.Property(u => u.Nome).IsRequired().HasMaxLength(100).HasColumnName("NOME");
            builder.Property(u => u.Email).IsRequired().HasMaxLength(100).HasColumnName("EMAIL");
            builder.Property(u => u.Senha).IsRequired().HasMaxLength(255).HasColumnName("SENHA");
            builder.Property(u => u.DataCriacao).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("DATACRIACAO");
           
            builder.Property(u => u.Perfil).IsRequired().HasColumnName("PERFIL");
            builder.Property(u => u.EmpresaId).HasColumnName("EMPRESA");
            builder.HasOne(u => u.Empresa).WithMany(e => e.Usuarios).HasForeignKey(u => u.EmpresaId);
            
        }

         
    }
}
    