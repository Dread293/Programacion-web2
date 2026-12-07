using Practica01.Enums;

namespace Practica01.Models;

public class Supplier
{
    public int Id { get; set; }
    public int Nit { get; set; }
    public string? CompanyName { get; set; }
    public int Phone { get; set; }
    public string? Email { get; set; }
    public States State { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public ICollection<Input>? Inputs { get; set; }
}