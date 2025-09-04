using API_RH_DIGITAL.Models.Classes;

namespace API_RH_DIGITAL.Models.Dtos
{
    public class NovoFuncionarioDto
    {
       
     
        public Pessoa Pessoa { get; set; } = null!;
        public int EmpresaId { get; set; }
     

        public DateTime DataContratacao { get; set; }
        public string? Celular { get; set; }
        public string? Email { get; set; }
     
     
    }
}
