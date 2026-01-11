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
    public class IndexModel : PageModel
    {
        private readonly Proiect_SalaFitness.Data.Proiect_SalaFitnessContext _context;

        public IndexModel(Proiect_SalaFitness.Data.Proiect_SalaFitnessContext context)
        {
            _context = context;
        }

        public IList<ClassSession> ClassSession { get;set; } = default!;

        public async Task OnGetAsync()
        {
            ClassSession = await _context.ClassSession
    .Include(c => c.Trainer)
    .OrderBy(c => c.ScheduledAt)
    .ToListAsync();


        }
    }
}
