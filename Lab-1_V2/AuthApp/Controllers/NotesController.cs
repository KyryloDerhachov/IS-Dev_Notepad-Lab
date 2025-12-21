using AuthApp.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AuthApp.Controllers;

[Route("api/notes")]
[ApiController]
[Authorize]
public class NotesController : ControllerBase
{
    private readonly INoteService _noteService;

    public NotesController(INoteService noteService)
    {
        _noteService = noteService;
    }

    [HttpGet]
    public async Task<IActionResult> GetNotes([FromQuery] string? titleFilter, [FromQuery] DateTime? dateFrom)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var notes = await _noteService.GetNotesAsync(userId, titleFilter, dateFrom);
        return Ok(new { success = true, data = notes });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetNote(Guid id)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var note = await _noteService.GetNoteByIdAsync(id, userId);
        if (note == null) return NotFound(new { success = false, message = "Note not found" });
        return Ok(new { success = true, data = note });
    }

    [HttpPost]
    public async Task<IActionResult> CreateNote([FromBody] CreateOrUpdateNoteRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest(new { success = false, message = "Title is required" });
        }
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var note = await _noteService.CreateNoteAsync(userId, request);
        return CreatedAtAction(nameof(GetNote), new { id = note.Id }, new { success = true, data = note });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateNote(Guid id, [FromBody] CreateOrUpdateNoteRequest request)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _noteService.UpdateNoteAsync(id, userId, request);
        if (!result.Success)
            return BadRequest(new { success = false, message = result.ErrorMessage });
        return Ok(new { success = true, message = "Note updated" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteNote(Guid id)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _noteService.DeleteNoteAsync(id, userId);
        if (!result.Success)
            return BadRequest(new { success = false, message = result.ErrorMessage });
        return Ok(new { success = true, message = "Note deleted" });
    }
}