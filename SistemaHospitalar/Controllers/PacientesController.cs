
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaHospitalar.Data;
using SistemaHospitalar.Entities;

namespace SistemaHospitalar.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PacientesController : ControllerBase
{
    private readonly SistemaHospitalarContext _db;
    public PacientesController(SistemaHospitalarContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Get() =>
        Ok(await _db.Pacientes.AsNoTracking().ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var p = await _db.Pacientes.FindAsync(id);
        return p is null ? NotFound() : Ok(p);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Paciente dto)
    {
        // simples proteção de CPF duplicado
        var exists = await _db.Pacientes.AnyAsync(x => x.Cpf == dto.Cpf);
        if (exists) return Conflict("CPF já cadastrado.");

        _db.Pacientes.Add(dto);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Paciente dto)
    {
        var p = await _db.Pacientes.FindAsync(id);
        if (p is null) return NotFound();

        p.Nome = dto.Nome;
        p.Cpf = dto.Cpf;
        p.DataNascimento = dto.DataNascimento;
        p.Numero = dto.Numero;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _db.Pacientes.FindAsync(id);
        if (p is null) return NotFound();

        _db.Pacientes.Remove(p);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
