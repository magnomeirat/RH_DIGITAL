// Classe Funcionario
using API_RH_DIGITAL.Models.Classes;

namespace API_RH_DIGITAL.Models
{
    public class Funcionario
    {
        public int Id { get; set; }

        // FK Pessoa e Empresa
        public int PessoaId { get; set; }
        public Pessoa Pessoa { get; set; } = null!;
        public int EmpresaId { get; set; }
        public Empresa Empresa { get; set; } = null!;

        public DateTime DataContratacao { get; set; }
        public string? Celular { get; set; }
        public string? Email { get; set; }
        public DateTime? DataDemissao { get; set; }
        public List<RegistroPonto>? RegistrosPonto { get; set; }
    }
}