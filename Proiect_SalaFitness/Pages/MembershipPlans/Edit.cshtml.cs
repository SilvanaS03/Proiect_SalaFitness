using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proiect_SalaFitness.Data;
using Proiect_SalaFitness.Models;

namespace Proiect_SalaFitness.Pages.MembershipPlans
{
    public class EditModel : PageModel
    {
        private readonly Proiect_SalaFitness.Data.Proiect_SalaFitnessContext _context;

        public EditModel(Proiect_SalaFitness.Data.Proiect_SalaFitnessContext context)
        {
            _context = context;
        }

        [BindProperty]
        public MembershipPlan MembershipPlan { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var membershipplan =  await _context.MembershipPlan.FirstOrDefaultAsync(m => m.ID == id);
            if (membershipplan == null)
            {
                return NotFound();
            }
            MembershipPlan = membershipplan;
            return Page();
        }

     
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(MembershipPlan).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MembershipPlanExists(MembershipPlan.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool MembershipPlanExists(int id)
        {
            return _context.MembershipPlan.Any(e => e.ID == id);
        }
    }
}
