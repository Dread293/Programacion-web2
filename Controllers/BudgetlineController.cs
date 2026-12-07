using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practica01.Data;
using Practica01.Models;
using Practica01.Dto;
using System.Runtime.Intrinsics.X86;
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
        [HttpGet]
        public async Task<BudgetlineResponseDto>buscarporid(int id)
        {
           var data=await _context.BudgetLines.Where(bl=>bl.State==Enums.States.enabled && bl.DeletedAt==null)
           .Select(
            bl =>new BudgetlineResponseDto(
                bl.Id,
                bl.Code,
                bl.Name,
                bl.DependsOf,
                bl.Slug,
                
            )).ToString();
            return data;
        }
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


    }
}
