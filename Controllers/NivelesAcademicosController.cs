using gestion_academica_api.Data;
using gestion_academica_api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace gestion_academica_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NivelesAcademicosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public NivelesAcademicosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET api/NivelesAcademicos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<NivelAcademico>>> GetNiveles()
        {
            return await _context.NivelesAcademicos
                .OrderBy(n => n.Orden)
                .ToListAsync();
        }

        // GET api/NivelesAcademicos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<NivelAcademico>> GetNivel(int id)
        {
            var nivel = await _context.NivelesAcademicos.FindAsync(id);

            if (nivel == null) return NotFound();
            return nivel;
        }
    }
}