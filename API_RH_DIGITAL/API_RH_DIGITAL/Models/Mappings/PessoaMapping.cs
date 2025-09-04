// Mapping PessoaMapping
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API_RH_DIGITAL.Models.Mappings
{
    public class PessoaMapping : IEntityTypeConfiguration<Pessoa>
    {
        public void Configure(EntityTypeBuilder<Pessoa> builder)
        {
            builder.ToTable("PESSOA");

            builder.HasKey(p => p.Id);
            builder.Property(p => p.Id).HasColumnName("ID").ValueGeneratedOnAdd();

            builder.Property(p => p.Cpf).IsRequired().HasMaxLength(11).HasColumnName("CPF");
            builder.HasIndex(p => p.Cpf).IsUnique();

            builder.Property(p => p.Nome).IsRequired().HasMaxLength(255).HasColumnName("NOME");
            builder.Property(p => p.NomeSocial).HasMaxLength(255).HasColumnName("NOME_SOCIAL");
            builder.Property(p => p.DataNascimento).IsRequired().HasColumnName("DATA_NASCIMENTO");
            builder.Property(p => p.Sexo).IsRequired().HasColumnName("SEXO");
            builder.Property(p => p.DataCadastro).IsRequired()
                   .HasDefaultValueSql("CURRENT_TIMESTAMP")
                   .HasColumnName("DATA_CADASTRO");
        }
    }
}