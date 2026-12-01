using System.Data;
using Practica01.Enums;

namespace Practica01.Models;

public class ArticuloEntidades
{
    public int Id { get; }
    public int ArticuloId { get; }
    public int EntidadId { get; }
    public int Stock { get; set; }
    public States State { get; set; }
    public string? slug { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime DeletedAt { get; set; }
}