namespace API_RH_DIGITAL.Models.Classes
{
    public class Empresa
    {
        public int Id { get; set; }
        
        public required string Cnpj { get; set; }
        public required string RazaoSocial { get; set; }
        public required string? NomeFantasia { get; set; }
        public required DateTime DataCadastro { get; set; } = DateTime.Now;
        public DateTime? DataInativacao { get; set; } 
        public List<Usuario>? Usuarios { get; set; }
        public List<Funcionario>? Funcionarios { get; set; }

    }
}
