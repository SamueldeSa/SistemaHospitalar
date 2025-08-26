using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaHospitalar.Data;
using SistemaHospitalar.Entities;

namespace SistemaHospitalar.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MedicosController : ControllerBase
{
    private readonly SistemaHospitalarContext _db;
    public MedicosController(SistemaHospitalarContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Get() =>
        Ok(await _db.Medicos.AsNoTracking().ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var m = await _db.Medicos.FindAsync(id);
        return m is null ? NotFound() : Ok(m);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Medico dto)
    {
        var exists = await _db.Medicos.AnyAsync(x => x.Crm == dto.Crm);
        if (exists) return Conflict("CRM já cadastrado.");

        _db.Medicos.Add(dto);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Medico dto)
    {
        var m = await _db.Medicos.FindAsync(id);
        if (m is null) return NotFound();

        m.Nome = dto.Nome;
        m.Crm = dto.Crm;
        m.Especialidade = dto.Especialidade;
        m.Telefone = dto.Telefone;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var m = await _db.Medicos.FindAsync(id);
        if (m is null) return NotFound();

        _db.Medicos.Remove(m);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}

