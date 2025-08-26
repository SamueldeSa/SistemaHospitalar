namespace SistemaHospitalar.DTOs;

public record AuthResponseDto(
    string Token,
    string Nome,
    string Email,
    string Perfil
);
