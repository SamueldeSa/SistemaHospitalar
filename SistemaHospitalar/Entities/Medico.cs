namespace SistemaHospitalar.Entities
{
    public class Medico
    {
        public int Id { get; set; }
        public string Nome { get; set; } = default!;
        public string Crm { get; set; } = default!;
        public string Especialidade { get; set; } = default!;
        public string? Telefone { get; set; }

    }
}