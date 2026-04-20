namespace Infrastructure;

/// Infrastructure/Repositories/TicketRepository.cs
using Dapper;
using Domain;
using Microsoft.EntityFrameworkCore;
using System.Data;

public class TicketRepository
{
    private readonly AppDbContext _context;
    private readonly IDbConnection _connection;

    public TicketRepository(AppDbContext context, IDbConnection connection)
    {
        _context = context;
        _connection = connection;
    }

    // EF Core (standard CRUD)
    public async Task<List<Ticket>> GetAllAsync()
    {
        return await _context.Tickets
            .AsNoTracking() // optimisation
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<Ticket?> GetByIdAsync(Guid id)
    {
        return await _context.Tickets.FindAsync(id);
    }

    public async Task AddAsync(Ticket ticket)
    {
        await _context.Tickets.AddAsync(ticket);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Ticket ticket)
    {
        _context.Tickets.Update(ticket);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket != null)
        {
            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();
        }
    }

    // 🔥 DAPPER (ultra performant)
    public async Task<IEnumerable<Ticket>> GetOpenTicketsFast()
    {
        var sql = "SELECT * FROM Tickets WHERE Status = @status";
        return await _connection.QueryAsync<Ticket>(sql, new { status = "OPEN" });
    }
}