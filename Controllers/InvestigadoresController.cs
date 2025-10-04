using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using InvestigadoresAPI.Models;



namespace InvestigadoresAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvestigadoresController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InvestigadoresController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Investigadores
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Investigador>>> GetInvestigadores()
        {
            return await _context.Investigadores.ToListAsync();
        }

        // GET: api/Investigadores/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Investigador>> GetInvestigador(int id)
        {
            var investigador = await _context.Investigadores.FindAsync(id);
            if (investigador == null) return NotFound();
            return investigador;
        }

        // POST: api/Investigadores
        [HttpPost]
        public async Task<ActionResult<Investigador>> PostInvestigador(Investigador investigador)
        {
            _context.Investigadores.Add(investigador);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetInvestigador), new { id = investigador.Id }, investigador);
        }

        // PUT: api/Investigadores/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutInvestigador(int id, Investigador investigador)
        {
            if (id != investigador.Id) return BadRequest();
            _context.Entry(investigador).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InvestigadorExists(id)) return NotFound();
                throw;
            }
            return NoContent();
        }

        // DELETE: api/Investigadores/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInvestigador(int id)
        {
            var investigador = await _context.Investigadores.FindAsync(id);
            if (investigador == null) return NotFound();
            _context.Investigadores.Remove(investigador);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool InvestigadorExists(int id)
        {
            return _context.Investigadores.Any(e => e.Id == id);
        }
    }
}