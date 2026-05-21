using HelpDesk.Results.Models;

namespace HelpDesk.Results.Services;

public sealed class InMemoryTicketRepository : ITicketRepository
{
    private readonly List<Ticket> _tickets = new()
    {
        new(1, "Printer not working", "Open", 2, DateTime.UtcNow),
        new(2, "Network slow", "In Progress", 1, DateTime.UtcNow.AddDays(-1)),
        new(3, "Monitor broken", "Closed", 3, DateTime.UtcNow.AddDays(-5))
    };

    public IEnumerable<Ticket> GetAll() => _tickets.AsReadOnly();

    public Ticket? GetById(int id) => _tickets.FirstOrDefault(t => t.Id == id);

    public Ticket Create(string title, int priority)
    {
        var newId = _tickets.Max(t => t.Id) + 1;
        var ticket = new Ticket(newId, title, "Open", priority, DateTime.UtcNow);
        _tickets.Add(ticket);
        return ticket;
    }
}