namespace API_RH_DIGITAL.Models.Dtos
{
    public class EmpresaDto
    {
        public int? Id { get; set; }
        public required string Cnpj { get; set; }
        public required string RazaoSocial { get; set; }
        public required string? NomeFantasia { get; set; }
    }
}
