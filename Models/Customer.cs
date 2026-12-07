using Practica01.Enums;

namespace Practica01.Models;

public class Customer
{
    public int Id { get; set; }
    public int? PersonId { get; set; }
    public string? LastName { get; set; }
    public Genders Gender { get; set; }
    public int Phone { get; set; }
    public States State { get; set; }
    public string? Slug { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Person? Person { get; set; }
    public ICollection<Output>? Outputs { get; set; }
}