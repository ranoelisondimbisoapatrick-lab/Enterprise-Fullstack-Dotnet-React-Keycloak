// Api/Controllers/TicketsController.cs
using Domain;
using Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize] // 🔐 sécurisé
public class TicketsController : ControllerBase
{
    private readonly TicketRepository _repo;

    public TicketsController(TicketRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _repo.GetAllAsync();
        return Ok(data);
    }

    [HttpGet("fast")]
    public async Task<IActionResult> GetFast()
    {
        var data = await _repo.GetOpenTicketsFast();
        return Ok(data);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var ticket = await _repo.GetByIdAsync(id);
        if (ticket == null) return NotFound();
        return Ok(ticket);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Ticket ticket)
    {
        await _repo.AddAsync(ticket);
        return CreatedAtAction(nameof(Get), new { id = ticket.Id }, ticket);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, Ticket updated)
    {
        var ticket = await _repo.GetByIdAsync(id);
        if (ticket == null) return NotFound();

        ticket.Title = updated.Title;
        ticket.Description = updated.Description;
        ticket.Status = updated.Status;

        await _repo.UpdateAsync(ticket);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _repo.DeleteAsync(id);
        return NoContent();
    }
}