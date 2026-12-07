using Practica01.Enums;

namespace Practica01.Models;

public class User
{
    public int Id { get; set; }
    public int? EntityId { get; set; }
    public int? PersonId { get; set; }
    public string? Username { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
    public States State { get; set; }
    public string? Slug { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Entity? Entity { get; set; }
    public Person? Person { get; set; }
}