// Mapping FuncionarioMapping
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API_RH_DIGITAL.Models.Mappings
{
    public class FuncionarioMapping : IEntityTypeConfiguration<Funcionario>
    {
        public void Configure(EntityTypeBuilder<Funcionario> builder)
        {
            builder.ToTable("FUNCIONARIO");

            builder.HasKey(f => f.Id);
            builder.Property(f => f.Id).HasColumnName("ID").ValueGeneratedOnAdd();

            builder.Property(f => f.DataContratacao).IsRequired().HasColumnName("DATA_CONTRATACAO");
            builder.Property(f => f.Celular).HasMaxLength(20).HasColumnName("CELULAR");
            builder.Property(f => f.Email).HasMaxLength(255).HasColumnName("EMAIL");
            builder.Property(f => f.DataDemissao).HasColumnName("DATA_DEMISSAO");

            // Relacionamento Pessoa
            builder.HasOne(f => f.Pessoa)
                   .WithMany(p => p.Funcionarios)
                   .HasForeignKey(f => f.PessoaId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento Empresa
            builder.HasOne(f => f.Empresa)
                   .WithMany(e => e.Funcionarios)
                   .HasForeignKey(f => f.EmpresaId)
                   .OnDelete(DeleteBehavior.Restrict);


        }
    }
}