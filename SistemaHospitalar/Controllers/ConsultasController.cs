using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaHospitalar.Data;
using SistemaHospitalar.Entities;
using SistemaHospitalar.DTOs;
using Microsoft.AspNetCore.Authorization;   

namespace SistemaHospitalar.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConsultasController : ControllerBase
{
    private readonly SistemaHospitalarContext _db;
    public ConsultasController(SistemaHospitalarContext db) => _db = db;

    // GET /api/consultas
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ConsultaResponseDto>>> Get()
    {
        var list = await _db.Consultas
            .AsNoTracking()
            .Include(c => c.Paciente)
            .Include(c => c.Medico)
            .Select(c => new ConsultaResponseDto(
                c.Id,
                c.DataHora,
                c.Observacoes,
                c.PacienteId,
                c.Paciente!.Nome,
                c.MedicoId,
                c.Medico!.Nome
            ))
            .ToListAsync();

        return Ok(list);
    }

    // GET /api/consultas/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ConsultaResponseDto>> GetById(int id)
    {
        var c = await _db.Consultas
            .Include(x => x.Paciente)
            .Include(x => x.Medico)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (c is null) return NotFound();

        var dto = new ConsultaResponseDto(
            c.Id,
            c.DataHora,
            c.Observacoes,
            c.PacienteId,
            c.Paciente!.Nome,
            c.MedicoId,
            c.Medico!.Nome
        );

        return Ok(dto);
    }

        
    [Authorize(Roles = "Admin,Medico")]
    [HttpPost]
    public async Task<ActionResult<ConsultaResponseDto>> Create(ConsultaCreateDto dto)
    {
            
        if (!await _db.Pacientes.AnyAsync(x => x.Id == dto.PacienteId))
            return BadRequest("PacienteId inválido.");
        if (!await _db.Medicos.AnyAsync(x => x.Id == dto.MedicoId))
            return BadRequest("MedicoId inválido.");

        var entity = new Consulta
        {
            DataHora = dto.DataHora,
            Observacoes = dto.Observacoes,
            PacienteId = dto.PacienteId,
            MedicoId = dto.MedicoId
        };

        _db.Consultas.Add(entity);
        await _db.SaveChangesAsync();

        var pac = await _db.Pacientes.FindAsync(entity.PacienteId);
        var med = await _db.Medicos.FindAsync(entity.MedicoId);

        var resp = new ConsultaResponseDto(
            entity.Id,
            entity.DataHora,
            entity.Observacoes,
            entity.PacienteId,
            pac!.Nome,
            entity.MedicoId,
            med!.Nome
        );

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, resp);
    }

        
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ConsultaUpdateDto dto)
    {
        var c = await _db.Consultas.FindAsync(id);
        if (c is null) return NotFound();

        if (!await _db.Pacientes.AnyAsync(x => x.Id == dto.PacienteId))
            return BadRequest("PacienteId inválido.");
        if (!await _db.Medicos.AnyAsync(x => x.Id == dto.MedicoId))
            return BadRequest("MedicoId inválido.");

        c.DataHora = dto.DataHora;
        c.Observacoes = dto.Observacoes;
        c.PacienteId = dto.PacienteId;
        c.MedicoId = dto.MedicoId;

        await _db.SaveChangesAsync();
        return NoContent();
    }

        
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await _db.Consultas.FindAsync(id);
        if (c is null) return NotFound();

        _db.Consultas.Remove(c);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
