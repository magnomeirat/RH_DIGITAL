namespace API_RH_DIGITAL.Models
{
    public enum TipoPonto
    {
        ENTRADA,
        SAIDA
    }

    public class RegistroPonto
    {
        public int Id { get; set; }

        public int FuncionarioId { get; set; }
        public Funcionario Funcionario { get; set; } = null!;

        public DateTime DataRegistro { get; set; }
        public string? Observacao { get; set; }

        public int? IncluidoPorId { get; set; }
        public Funcionario? IncluidoPor { get; set; }

        public TipoPonto Tipo { get; set; }
        public DateTime DataCadastro { get; set; }
    }
}
