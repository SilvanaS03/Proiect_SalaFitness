using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Proiect_SalaFitness.Data;
using Proiect_SalaFitness.Models;

namespace Proiect_SalaFitness.Pages.Members
{
    public class IndexModel : PageModel
    {
        private readonly Proiect_SalaFitness.Data.Proiect_SalaFitnessContext _context;

        public IndexModel(Proiect_SalaFitness.Data.Proiect_SalaFitnessContext context)
        {
            _context = context;
        }

        public IList<Member> Member { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Member = await _context.Member
         .Include(m => m.MembershipPlan)
         .ToListAsync();

        }
    }
}
