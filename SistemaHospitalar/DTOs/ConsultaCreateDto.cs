namespace SistemaHospitalar.DTOs;

public record ConsultaCreateDto(
    DateTime DataHora,
    string? Observacoes,
    int PacienteId,
    int MedicoId
);
