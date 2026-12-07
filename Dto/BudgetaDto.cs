using System.ComponentModel.DataAnnotations;

namespace Practica01.Dto;

public class BudgetLineRequestDto
{
    [Required]
    public string Code;
    public string Name;
    public int? DependsOf;
    
}

public class BudgetLineUpdate
{
    public int id;
    public string Code;
    public string Name;
    public int? DependsOf;
}
//respuesta
public record BudgetlineResponseDto(
    int Id,
    string Code,
    string Name,
    int DependsOf,
    string? ParentBudgetLine,
    IEnumerable<BugetLineSummaryDto> SuBudgetLines
);


public record BugetLineSummaryDto(
    int Id,
    string code,
    string Slug
); 