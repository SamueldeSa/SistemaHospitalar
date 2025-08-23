namespace SistemaHospitalar.Entities
{
    public class Usuario
    {
        public int Id { get; set; }    
        public string Nome { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string SenhaHash { get; set; } = default!;
        public string Perfil {  get; set; } = "Paciente"; //Admin, paciente e medico
    }
}
