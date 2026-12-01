using Practica01.Enums;

namespace Practica01.Models;

public class Proveedores
{
    public int Id { get; }
    public int? Nit { get; set; }
    public string? NombreCompania { get; set; }
    public int? Telefono { get; set; }
    public string? email { get; set; }
    public States state { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime DeletedAt { get; set; }
    public ICollection<Inputs>? Inputs { get; set; }
}