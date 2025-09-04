namespace API_RH_DIGITAL.Models.Dtos
{
    public class UsuarioLoginDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Perfil { get; set; } = null!;
        public int EmpresaId { get; set; }
        public string EmpresaNome { get; set; } = null!;
    }
}
