using Practica01.Enums;

namespace Practica01.Models;

public class Entity
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public int ContactNumber { get; set; }
    public string? Address { get; set; }
    public States State { get; set; }
    public string? Slug { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public ICollection<ArticleEntity>? ArticleEntities { get; set; }
    public ICollection<Input>? Inputs { get; set; }
    public ICollection<Output>? Outputs { get; set; }
    public ICollection<User>? Users { get; set; }
}