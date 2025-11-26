using gestion_academica_api.Data;
using gestion_academica_api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace gestion_academica_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CursosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CursosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Cursos/Nivel/3?page=1&pageSize=5
        [HttpGet("Nivel/{nivelId}")]
        public async Task<ActionResult<IEnumerable<Curso>>> ListarCursosPorNivel(
            int nivelId,
            int page = 1,
            int pageSize = 5)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 5;

            var query = _context.Cursos
                .Include(c => c.NivelAcademico)    
                .Where(c => c.NivelAcademicoId == nivelId)
                .OrderBy(c => c.CursoId);

            // Paginación
            var totalRegistros = await query.CountAsync();
            var totalPaginas = (int)Math.Ceiling(totalRegistros / (double)pageSize);

            var cursos = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Resultado con metadatos
            return Ok(new
            {
                Page = page,
                PageSize = pageSize,
                TotalRegistros = totalRegistros,
                TotalPaginas = totalPaginas,
                Data = cursos
            });
        }

        // GET: api/Cursos  (Listar todos con nivel incluido)
[HttpGet]
public async Task<ActionResult<IEnumerable<Curso>>> GetCursos()
{
    var cursos = await _context.Cursos
        .Include(c => c.NivelAcademico)
        .ToListAsync();

    return Ok(cursos);
}

// POST: api/Cursos (Crear un curso)
[HttpPost]
public async Task<ActionResult<Curso>> CrearCurso(Curso curso)
{
    _context.Cursos.Add(curso);
    await _context.SaveChangesAsync();

    return CreatedAtAction(nameof(GetCursos), new { id = curso.CursoId }, curso);
}

// PUT: api/Cursos/5 (Actualizar curso)
[HttpPut("{id}")]
public async Task<IActionResult> ActualizarCurso(int id, Curso curso)
{
    if (id != curso.CursoId)
        return BadRequest("El ID enviado no coincide con el curso.");

    _context.Entry(curso).State = EntityState.Modified;

    try
    {
        await _context.SaveChangesAsync();
    }
    catch (DbUpdateConcurrencyException)
    {
        if (!_context.Cursos.Any(c => c.CursoId == id))
            return NotFound();

        throw;
    }

    return NoContent();
}
    }
}