using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Proiect_SalaFitness.Data;
using Proiect_SalaFitness.Models;
using Microsoft.EntityFrameworkCore;

namespace Proiect_SalaFitness.Pages.Members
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
            var plans = await _context.MembershipPlan
                .OrderBy(p => p.Name)
                .ToListAsync();

            MembershipPlanOptions = new SelectList(plans, "ID", "Name");
            return Page();
        }


        [BindProperty]
        public Member Member { get; set; } = default!;
        public SelectList MembershipPlanOptions { get; set; } = default!;


       
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                var plans = await _context.MembershipPlan
                    .OrderBy(p => p.Name)
                    .ToListAsync();

                MembershipPlanOptions = new SelectList(plans, "ID", "Name");
                return Page();
            }


            _context.Member.Add(Member);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
