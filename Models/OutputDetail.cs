using Practica01.Enums;

namespace Practica01.Models;

public class OutputDetail
{
    public int Id { get; set; }
    public int? OutputId { get; set; }
    public int? BalanceId { get; set; }
    public int Quantity { get; set; }
    public DateTime PurchaseDate { get; set; }
    public States State { get; set; }
    public string? Slug { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Output? Output { get; set; }
    public Balance? Balance { get; set; }
}