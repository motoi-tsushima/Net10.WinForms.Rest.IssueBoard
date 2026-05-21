using Api.Rest.IssueBoard.Data;
using Api.Rest.IssueBoard.Mapping;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.Rest.IssueBoard.Dtos;

namespace Api.Rest.IssueBoard.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IssuesController(IssuesDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<IssueListItemDto>>> GetAll()
    {
        var issues = await db.Issues
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();
        return Ok(issues.Select(i => i.ToListItemDto()));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<IssueDetailDto>> GetById(int id)
    {
        var issue = await db.Issues.FindAsync(id);
        if (issue is null) return NotFound();
        return Ok(issue.ToDetailDto());
    }

    [HttpPost]
    public async Task<ActionResult<IssueDetailDto>> Create([FromBody] IssueCreateDto dto)
    {
        var issue = dto.ToModel();
        db.Issues.Add(issue);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = issue.Id }, issue.ToDetailDto());
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<IssueDetailDto>> Update(int id, [FromBody] IssueUpdateDto dto)
    {
        var issue = await db.Issues.FindAsync(id);
        if (issue is null) return NotFound();
        issue.ApplyUpdate(dto);
        await db.SaveChangesAsync();
        return Ok(issue.ToDetailDto());
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var issue = await db.Issues.FindAsync(id);
        if (issue is null) return NotFound();
        db.Issues.Remove(issue);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
