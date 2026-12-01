using Practica01.Enums;

namespace Practica01.Models;

public class Inputs
{
    public int Id { get; }
    public int ProveedorId { get; }
    public int EntidadId { get; }
    public DateTime PurchaseDate { get; set; }
    public decimal TotalPrice { get; set; }
    public States State { get; set; }
    public string? slug { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime DeletedAt { get; set; }
}