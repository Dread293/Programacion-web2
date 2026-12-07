using Practica01.Enums;

namespace Practica01.Models;

public class InputDetail
{
    public int Id { get; set; }
    public int? InputId { get; set; }
    public int? ArticleEntitiesId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public States State { get; set; }
    public string? Slug { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Input? Input { get; set; }
    public ArticleEntity? ArticleEntity { get; set; }
    public Balance? Balance { get; set; }
}