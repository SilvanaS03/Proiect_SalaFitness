using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Proiect_SalaFitness.Data;
using SalaFitness.Models;
using Microsoft.EntityFrameworkCore;

namespace Proiect_SalaFitness.Pages.ClassSessions
{
    public class CreateModel : PageModel
    {
        private readonly Proiect_SalaFitness.Data.Proiect_SalaFitnessContext _context;

        public CreateModel(Proiect_SalaFitness.Data.Proiect_SalaFitnessContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var trainers = await _context.Trainer
                .OrderBy(t => t.FullName)
                .ToListAsync();

            TrainerOptions = new SelectList(trainers, "ID", "FullName");
            return Page();
        }


        [BindProperty]
        public ClassSession ClassSession { get; set; } = default!;
        public SelectList TrainerOptions { get; set; } = default!;


       
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                var trainers = await _context.Trainer
                    .OrderBy(t => t.FullName)
                    .ToListAsync();

                TrainerOptions = new SelectList(trainers, "ID", "FullName");
                return Page();
            }


            _context.ClassSession.Add(ClassSession);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
