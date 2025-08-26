namespace SistemaHospitalar.DTOs;

public record ConsultaUpdateDto(
    DateTime DataHora,
    string? Observacoes,
    int PacienteId,
    int MedicoId
);