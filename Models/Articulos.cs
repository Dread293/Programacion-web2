using Practica01.Enums;

namespace Practica01.Models;

public class Article
{
    public int Id { get; set; }
    public int? BudgetLineId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public States State { get; set; }
    public string? Slug { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public BudgetLine? BudgetLine { get; set; }
    public ICollection<ArticleEntity>? ArticleEntities { get; set; }
}