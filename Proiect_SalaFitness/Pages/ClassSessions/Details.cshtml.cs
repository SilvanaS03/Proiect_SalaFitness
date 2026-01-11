using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Proiect_SalaFitness.Data;
using SalaFitness.Models;

namespace Proiect_SalaFitness.Pages.ClassSessions
{
    public class DetailsModel : PageModel
    {
        private readonly Proiect_SalaFitness.Data.Proiect_SalaFitnessContext _context;

        public DetailsModel(Proiect_SalaFitness.Data.Proiect_SalaFitnessContext context)
        {
            _context = context;
        }

        public ClassSession ClassSession { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var classsession = await _context.ClassSession
    .Include(cs => cs.Trainer)
    .FirstOrDefaultAsync(m => m.ID == id);

            if (classsession == null)
            {
                return NotFound();
            }
            else
            {
                ClassSession = classsession;
            }
            return Page();
        }
    }
}
