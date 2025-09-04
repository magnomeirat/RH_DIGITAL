using API_RH_DIGITAL.Models.Classes;

namespace API_RH_DIGITAL.Models.Dtos
{
    public class NovaEmpresaDto
    {
 

        public required string Cnpj { get; set; }
        public required string RazaoSocial { get; set; }
        public required string? NomeFantasia { get; set; }
      
     
    }
}
