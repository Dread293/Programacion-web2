using Practica01.Enums;

namespace Practica01.Models;

public class Clientes
{
    public int Id { get; }
    public int PersonaId { get; set; }
    public string? LastName { get; set; }
    public States Gender { get; set; }
    public string? Telefono { get; set; }
    public States State { get; set; }
    public string? slug { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime DeletedAt { get; set; }
    public Personas? personas { get; set; }
}