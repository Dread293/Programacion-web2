using Practica01.Enums;

namespace Practica01.Models;

public class Balance
{
    public int Id { get; set; }
    public int? InputDetailId { get; set; }
    public int Quantity { get; set; }
    public States State { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public InputDetail? InputDetail { get; set; }
    public ICollection<OutputDetail>? OutputDetails { get; set; }
}