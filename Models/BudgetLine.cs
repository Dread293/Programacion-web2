using Practica01.Enums;

namespace Practica01.Models;

public class BudgetLine
{
    public int Id { get; set; }
    public int Code { get; set; }
    public string? Name { get; set; }
    public int? DependsOf { get; set; }
    public States State { get; set; }
    public string? Slug { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public BudgetLine? ParentBudgetLine { get; set; }
    public ICollection<BudgetLine>? ChildBudgetLines { get; set; }
    public ICollection<Article>? Articulos { get; set; }
}