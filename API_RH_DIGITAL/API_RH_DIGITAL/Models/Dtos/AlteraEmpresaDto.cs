namespace API_RH_DIGITAL.Models.Dtos
{
    public class AlteraEmpresaDto
    {
        public int Id { get; set; }
        public required string Cnpj { get; set; }
        public required string RazaoSocial { get; set; }
        public required string? NomeFantasia { get; set; }
        public DateTime? DataInativacao { get; set; }
    }
}
