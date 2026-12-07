using Practica01.Enums;

namespace Practica01.Models;

public class Output
{
    public int Id { get; set; }
    public int? CustomerId { get; set; }
    public int? EntityId { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal TotalPrice { get; set; }
    public States State { get; set; }
    public string? Slug { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Customer? Customer { get; set; }
    public Entity? Entity { get; set; }
    public ICollection<OutputDetail>? OutputDetails { get; set; }
}