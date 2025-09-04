namespace API_RH_DIGITAL.Models.Classes
{
    public class Usuario
    {
        public int Id { get; set; }
        public required string Nome { get; set; }
        public required string Email { get; set; }
        public required string Usuarioo { get; set; }
        public required string Senha { get; set; }
        public required DateTime? DataCriacao { get; set; } 
        public required int? EmpresaId { get; set; } 
        public required string Perfil { get; set; }
        public Empresa? Empresa { get; set; }

    }
}
