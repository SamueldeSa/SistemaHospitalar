namespace SistemaHospitalar.DTOs;

public record ConsultaResponseDto(
    int Id,
    DateTime DataHora,
    string? Observacoes,
    int PacienteId,
    string PacienteNome,
    int MedicoId,
    string MedicoNome
);
