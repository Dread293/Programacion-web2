using Practica01.Enums;

namespace Practica01.Models;

public class ArticleEntity
{
    public int Id { get; set; }
    public int? ArticleId { get; set; }
    public int? EntityId { get; set; }
    public int Stock { get; set; }
    public States State { get; set; }
    public string? Slug { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Article? Article { get; set; }
    public Entity? Entity { get; set; }
    public ICollection<InputDetail>? InputDetails { get; set; }
}