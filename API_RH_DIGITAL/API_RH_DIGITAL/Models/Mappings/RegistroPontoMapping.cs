using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API_RH_DIGITAL.Models.Mappings
{
    public class RegistroPontoMapping : IEntityTypeConfiguration<RegistroPonto>
    {
        public void Configure(EntityTypeBuilder<RegistroPonto> builder)
        {
            builder.ToTable("REGISTRO_PONTO");

            builder.HasKey(rp => rp.Id);
            builder.Property(rp => rp.Id).HasColumnName("ID").ValueGeneratedOnAdd();

            builder.Property(rp => rp.DataRegistro)
                   .IsRequired()
                   .HasColumnName("DATA_REGISTRO");

            builder.Property(rp => rp.Observacao)
                   .HasMaxLength(255)
                   .HasColumnName("OBSERVACAO");

            builder.Property(rp => rp.Tipo)
                   .IsRequired()
                   .HasColumnName("TIPO");

            builder.Property(rp => rp.DataCadastro)
                   .IsRequired()
                   .HasDefaultValueSql("CURRENT_TIMESTAMP")
                   .HasColumnName("DATA_CADASTRO");

            // Relacionamento com Funcionario
            builder.HasOne(rp => rp.Funcionario)
                   .WithMany(f => f.RegistrosPonto)
                   .HasForeignKey(rp => rp.FuncionarioId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento com Funcionario que incluiu manualmente
            builder.HasOne(rp => rp.IncluidoPor)
                   .WithMany()
                   .HasForeignKey(rp => rp.IncluidoPorId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
