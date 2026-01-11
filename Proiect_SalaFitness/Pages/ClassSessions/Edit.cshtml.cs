using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proiect_SalaFitness.Data;
using SalaFitness.Models;

namespace Proiect_SalaFitness.Pages.ClassSessions
{
    public class EditModel : PageModel
    {
        private readonly Proiect_SalaFitnessContext _context;

        public EditModel(Proiect_SalaFitnessContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ClassSession ClassSession { get; set; } = default!;

        public SelectList TrainerOptions { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var classsession = await _context.ClassSession
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ID == id);

            if (classsession == null)
            {
                return NotFound();
            }

            ClassSession = classsession;

            var trainers = await _context.Trainer
                .AsNoTracking()
                .OrderBy(t => t.FullName)
                .ToListAsync();

            TrainerOptions = new SelectList(trainers, "ID", "FullName", ClassSession.TrainerID);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                var trainers = await _context.Trainer
                    .AsNoTracking()
                    .OrderBy(t => t.FullName)
                    .ToListAsync();

                TrainerOptions = new SelectList(trainers, "ID", "FullName", ClassSession.TrainerID);

                return Page();
            }

            _context.Attach(ClassSession).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClassSessionExists(ClassSession.ID))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToPage("./Index");
        }

        private bool ClassSessionExists(int id)
        {
            return _context.ClassSession.Any(e => e.ID == id);
        }
    }
}
