namespace API_RH_DIGITAL.Models
{
    public class Pessoa
    {
        public int Id { get; set; }
        public string Cpf { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string? NomeSocial { get; set; }
        public DateTime DataNascimento { get; set; }
        public string Sexo { get; set; } = string.Empty;
        public DateTime DataCadastro { get; set; }

        // Navegação opcional
        public ICollection<Funcionario>? Funcionarios { get; set; }
    }
}