using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaHospitalar.Data;
using SistemaHospitalar.DTOs;
using SistemaHospitalar.Entities;
using SistemaHospitalar.Services;

namespace SistemaHospitalar.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly SistemaHospitalarContext _db;
    private readonly JwtTokenService _jwt;

    public AuthController(SistemaHospitalarContext db, JwtTokenService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

        
    [AllowAnonymous]
    [HttpPost("signup")]
    public async Task<ActionResult<AuthResponseDto>> Signup(SignupDto dto)
    {
        var perfil = string.IsNullOrWhiteSpace(dto.Perfil) ? "Paciente" : dto.Perfil.Trim();
        if (perfil is not ("Admin" or "Medico" or "Paciente"))
            return BadRequest("Perfil inválido. Use: Admin, Medico ou Paciente.");

        var email = dto.Email.Trim().ToLowerInvariant();
        var exists = await _db.Usuarios.AnyAsync(u => u.Email == email);
        if (exists) return Conflict("Email já cadastrado.");

        var user = new Usuario
        {
            Nome = dto.Nome.Trim(),
            Email = email,
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.Senha),  
            Perfil = perfil
        };

        _db.Usuarios.Add(user);
        await _db.SaveChangesAsync();

        var token = _jwt.GenerateToken(user);
        return Created("", new AuthResponseDto(token, user.Nome, user.Email, user.Perfil));
    }

        
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await _db.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
        if (user is null) return Unauthorized("Credenciais inválidas.");

        var ok = BCrypt.Net.BCrypt.Verify(dto.Senha, user.SenhaHash);
        if (!ok) return Unauthorized("Credenciais inválidas.");

        var token = _jwt.GenerateToken(user);
        return Ok(new AuthResponseDto(token, user.Nome, user.Email, user.Perfil));
    }
}

