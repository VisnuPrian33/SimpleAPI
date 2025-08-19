using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleAPI.Models;

namespace SimpleAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class F1teamController : ControllerBase
    {
        private readonly F1teamContext _context;

        public F1teamController(F1teamContext context)
        {
            _context = context;
        }

        // GET: api/F1team
        [HttpGet]
        [Authorize(Roles = "User,Admin")]
        public async Task<ActionResult<IEnumerable<F1team>>> GetF1teams()
        {
            return await _context.F1teams.ToListAsync();
        }

        // GET: api/F1team/5
        [HttpGet("{id}")]
        [Authorize(Roles = "User,Admin")]
        public async Task<ActionResult<F1team>> GetF1team(int id)
        {
            var f1team = await _context.F1teams.FindAsync(id);

            if (f1team == null)
            {
                return NotFound();
            }

            return f1team;
        }

        // PUT: api/F1team/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PutF1team(int id, F1team f1team)
        {
            if (id != f1team.Id)
            {
                return BadRequest();
            }

            _context.Entry(f1team).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!F1teamExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/F1team
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<F1team>> PostF1team(F1team f1team)
        {
            _context.F1teams.Add(f1team);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetF1team", new { id = f1team.Id }, f1team);
        }

        // DELETE: api/F1team/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteF1team(int id)
        {
            var f1team = await _context.F1teams.FindAsync(id);
            if (f1team == null)
            {
                return BadRequest("Not Found");
            }

            _context.F1teams.Remove(f1team);
            await _context.SaveChangesAsync();

            return Ok(f1team);
        }

        private bool F1teamExists(int id)
        {
            return _context.F1teams.Any(e => e.Id == id);
        }
    }
}
