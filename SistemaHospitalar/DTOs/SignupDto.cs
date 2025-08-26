namespace SistemaHospitalar.DTOs;

public record SignupDto(
    string Nome,
    string Email,
    string Senha,
    string Perfil 
);
