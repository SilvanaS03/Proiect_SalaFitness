using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Proiect_SalaFitness.Data;
using Proiect_SalaFitness.Models;

namespace Proiect_SalaFitness.Pages.Bookings
{
    public class IndexModel : PageModel
    {
        private readonly Proiect_SalaFitness.Data.Proiect_SalaFitnessContext _context;

        public IndexModel(Proiect_SalaFitness.Data.Proiect_SalaFitnessContext context)
        {
            _context = context;
        }

        public IList<Booking> Booking { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Booking = await _context.Booking
         .Include(b => b.Member)
         .Include(b => b.ClassSession)
         .ToListAsync();

        }
    }
}
