using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotesBFF.Data;
using NotesBFF.DTOs;
using NotesBFF.Models;
using System.Security.Claims;

namespace NotesBFF.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Todas las acciones requieren autenticación
    public class NotesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<NotesController> _logger;

        public NotesController(ApplicationDbContext context, ILogger<NotesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        private string GetCurrentUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
        }

        [HttpGet]
        public async Task<IActionResult> GetNotes()
        {
            try
            {
                var userId = GetCurrentUserId();
                var notes = await _context.Notes
                    .Where(n => n.UserId == userId)
                    .Include(n => n.User)
                    .OrderByDescending(n => n.UpdatedAt)
                    .Select(n => new NoteDto
                    {
                        Id = n.Id,
                        Title = n.Title,
                        Content = n.Content,
                        CreatedAt = n.CreatedAt,
                        UpdatedAt = n.UpdatedAt,
                        UserEmail = n.User!.Email ?? ""
                    })
                    .ToListAsync();

                return Ok(notes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener notas");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetNote(int id)
        {
            try
            {
                var userId = GetCurrentUserId();
                var note = await _context.Notes
                    .Where(n => n.Id == id && n.UserId == userId)
                    .Include(n => n.User)
                    .Select(n => new NoteDto
                    {
                        Id = n.Id,
                        Title = n.Title,
                        Content = n.Content,
                        CreatedAt = n.CreatedAt,
                        UpdatedAt = n.UpdatedAt,
                        UserEmail = n.User!.Email ?? ""
                    })
                    .FirstOrDefaultAsync();

                if (note == null)
                {
                    return NotFound(new { message = "Nota no encontrada" });
                }

                return Ok(note);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener nota {NoteId}", id);
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateNote([FromBody] CreateNoteDto model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var userId = GetCurrentUserId();
                var note = new Note
                {
                    Title = model.Title,
                    Content = model.Content,
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Notes.Add(note);
                await _context.SaveChangesAsync();

                var createdNote = await _context.Notes
                    .Where(n => n.Id == note.Id)
                    .Include(n => n.User)
                    .Select(n => new NoteDto
                    {
                        Id = n.Id,
                        Title = n.Title,
                        Content = n.Content,
                        CreatedAt = n.CreatedAt,
                        UpdatedAt = n.UpdatedAt,
                        UserEmail = n.User!.Email ?? ""
                    })
                    .FirstAsync();

                _logger.LogInformation("Nota creada: {NoteId} por usuario {UserId}", note.Id, userId);

                return CreatedAtAction(nameof(GetNote), new { id = note.Id }, createdNote);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear nota");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNote(int id, [FromBody] UpdateNoteDto model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var userId = GetCurrentUserId();
                var note = await _context.Notes
                    .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

                if (note == null)
                {
                    return NotFound(new { message = "Nota no encontrada" });
                }

                note.Title = model.Title;
                note.Content = model.Content;
                note.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                var updatedNote = await _context.Notes
                    .Where(n => n.Id == note.Id)
                    .Include(n => n.User)
                    .Select(n => new NoteDto
                    {
                        Id = n.Id,
                        Title = n.Title,
                        Content = n.Content,
                        CreatedAt = n.CreatedAt,
                        UpdatedAt = n.UpdatedAt,
                        UserEmail = n.User!.Email ?? ""
                    })
                    .FirstAsync();

                _logger.LogInformation("Nota actualizada: {NoteId} por usuario {UserId}", id, userId);

                return Ok(updatedNote);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar nota {NoteId}", id);
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNote(int id)
        {
            try
            {
                var userId = GetCurrentUserId();
                var note = await _context.Notes
                    .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

                if (note == null)
                {
                    return NotFound(new { message = "Nota no encontrada" });
                }

                _context.Notes.Remove(note);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Nota eliminada: {NoteId} por usuario {UserId}", id, userId);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar nota {NoteId}", id);
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }
    }
}