using API_RH_DIGITAL.Models.Classes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API_RH_DIGITAL.Models.Mappings
{
    public class EmpresaMapping : IEntityTypeConfiguration<Empresa>
    {
        public void Configure(EntityTypeBuilder<Empresa> builder)
        {
            builder.ToTable("EMPRESA");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("ID")
                .ValueGeneratedOnAdd();

            builder.Property(e => e.Cnpj)
                .IsRequired()
                .HasMaxLength(14)
                .HasColumnName("CNPJ");

            builder.HasIndex(e => e.Cnpj)
                .IsUnique();

            builder.Property(e => e.RazaoSocial)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("RAZAO_SOCIAL");

            builder.Property(e => e.NomeFantasia)
                .HasMaxLength(255)
                .HasColumnName("NOME_FANTASIA");

            builder.Property(e => e.DataCadastro)
                .IsRequired()
                .HasColumnName("DATA_CADASTRO")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.Property(e => e.DataInativacao)
                .HasColumnName("DATA_INATIVACAO");
        }
    }
}
