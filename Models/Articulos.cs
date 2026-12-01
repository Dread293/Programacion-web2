using System.Net.NetworkInformation;
using Practica01.Enums;

namespace Practica01.Models;

public class Articulos
{
    public int Id { get; }
    public int BudgetLineId { get; }
    public string? Name { get; set; }
    public string? Description { get; set; } 
    public States state { get; set; }
    public string? slug { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime DeletedAt { get; set; }
    public BudgetLine? BudgetLine { get; set; }
    public ICollection<ArticuloEntidades>? ArticuloEntidades { get; set; }
    public ICollection<Entidades>? Entidades { get; set; }
}