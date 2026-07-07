namespace TicketingSystem.Api.Models;

/// <summary>Kind of work a ticket represents. Stored as a string in the DB.</summary>
public enum TicketType
{
    Bug,
    Task,
    Story,
}
