using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practica01.Data;
using Practica01.Models;
using Practica01.Dto;
using System.Runtime.Intrinsics.X86;
using Microsoft.AspNetCore.Authorization;
namespace Practica01.Controllers
{
    [Route("api/v1/Budgetline")]
    [ApiController]
    public class BudgetlineController : ControllerBase
    {
        private AppDbContext _context;
        public BudgetlineController(AppDbContext context)
        {
            _context=context;
        }

        [Authorize]

        [HttpGet]
        public async Task<IEnumerable<BudgetLine>> GetAll()
        {
            var Data =await _context.BudgetLines.ToListAsync();
            return Data;
        }
        [HttpPost]
        public async Task<ActionResult<BudgetLine>> Create(BudgetLine budgetLine)
        {
            var now = DateTime.UtcNow;
            budgetLine.Id = 0;
            budgetLine.CreatedAt = now;
            budgetLine.UpdatedAt = now;
            budgetLine.DeletedAt = null;

            _context.BudgetLines.Add(budgetLine);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = budgetLine.Id }, budgetLine);
        }
        
        // public async Task<BudgetlineResponseDto?> BuscarPorId(int id)
        // {
        // var dto = await _context.BudgetLines
        //     .Where(bl => bl.Id == id && bl.State == Enums.States.enabled && bl.DeletedAt == null)
        //     .Select(bl => new BudgetlineResponseDto(
        //         bl.Id,
        //         bl.Code,
        //         bl.Name,
        //         bl.DependsOf,
        //         bl.ParentBudgetLine != null ? bl.ParentBudgetLine.Name : null,
        //         bl.SubBudgetLines
        //         .Where(sub => sub.State == Enums.States.enabled && sub.DeletedAt == null)
        //         .Select(sub => new BugetLineSummaryDto(
        //             sub.Id,
        //             sub.Code,
        //             sub.Slug
        //         ))
        //     ))
        // .FirstOrDefaultAsync();
        // return dto;
        // }   
        [HttpPut("{id}")]

        
        public async Task<BudgetLine>Update(int id,BudgetLine budgetLine)
        {
            BudgetLine budgetLineUpdatedAt=null;
            if (budgetLine.Id == id)
            {
                budgetLineUpdatedAt=await _context.BudgetLines.FirstOrDefaultAsync(b1=>b1.Id==id);
            }
            if(budgetLineUpdatedAt is not null)
            {
                budgetLineUpdatedAt.Id=id;
                budgetLineUpdatedAt.Code=budgetLine.Code;
                budgetLineUpdatedAt.Name=budgetLine.Name;
                budgetLineUpdatedAt.DependsOf=budgetLine.DependsOf;
                budgetLineUpdatedAt.UpdatedAt=budgetLine.UpdatedAt;
                await _context.SaveChangesAsync();
                return budgetLineUpdatedAt;
            }
            else
            {
                return budgetLineUpdatedAt;
            }
        }

        [HttpGet("slug/{slug}")]
        public async Task<ActionResult<BudgetLine>> BuscarPorSlug(string slug)
        {
            var line = await _context.BudgetLines
            .FirstOrDefaultAsync(bl => bl.Slug == slug && bl.DeletedAt == null);

        if (line == null)
            return NotFound();

        return Ok(line);
        }
        [HttpPut("slug/{slug}")]
        public async Task<ActionResult<BudgetLine>> UpdateBySlug(string slug, BudgetLine budgetLine)
        {
            var line = await _context.BudgetLines
            .FirstOrDefaultAsync(bl => bl.Slug == slug && bl.DeletedAt == null);

        if (line == null)
        return NotFound();

        line.Code = budgetLine.Code;
        line.Name = budgetLine.Name;
        line.Slug = budgetLine.Slug;
        line.DependsOf = budgetLine.DependsOf;
        line.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(line);
    }   

    }
}
