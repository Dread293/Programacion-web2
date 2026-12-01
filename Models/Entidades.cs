using Practica01.Enums;

namespace Practica01.Models;

public class Entidades
{
    public int Id { get; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? ContactNumber { get; set; }
    public string? Address { get; set; }
    public States State { get; set; }
    public string? slug { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime DeletedAt { get; set; }
    public ICollection<Inputs>? Inputs { get; set; }
}