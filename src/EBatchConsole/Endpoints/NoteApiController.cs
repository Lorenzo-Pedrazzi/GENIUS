using System.Security.Claims;
using EBatchConsole.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EBatchConsole.Endpoints;

/// <summary>
/// API JSON per il front-end Tiptap delle note personali.
/// Endpoint protetti da cookie auth (utente Blazor loggato).
/// </summary>
[ApiController]
[Route("api/note")]
[Authorize]
public class NoteApiController(IPagineService pagine) : ControllerBase
{
    public record SearchHitDto(string Tipo, string Id, string Titolo, string Sottotitolo, string Url);
    public record SaveContentRequest(string ContentJson);
    public record SaveTitleRequest(string Titolo, string Icona);

    private string? UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");

    [HttpGet("ref-search")]
    public async Task<IActionResult> RefSearch([FromQuery] string? q = null, [FromQuery] string? tipo = null)
    {
        var uid = UserId;
        if (uid is null) return Unauthorized();
        var hits = await pagine.SearchRefsAsync(uid, q ?? "", take: 32, tipo);
        return Ok(hits.Select(h => new SearchHitDto(h.Tipo, h.Id, h.Titolo, h.Sottotitolo, h.Url)));
    }

    [HttpPost("{id:int}/content")]
    public async Task<IActionResult> SaveContent(int id, [FromBody] SaveContentRequest req)
    {
        var uid = UserId;
        if (uid is null) return Unauthorized();
        if (req?.ContentJson is null) return BadRequest();
        await pagine.SetContentAsync(id, uid, req.ContentJson);
        return Ok();
    }

    [HttpPost("{id:int}/title")]
    public async Task<IActionResult> SaveTitle(int id, [FromBody] SaveTitleRequest req)
    {
        var uid = UserId;
        if (uid is null) return Unauthorized();
        if (req is null) return BadRequest();
        await pagine.RinominaAsync(id, uid, req.Titolo ?? "", req.Icona ?? "📄");
        return Ok();
    }
}
