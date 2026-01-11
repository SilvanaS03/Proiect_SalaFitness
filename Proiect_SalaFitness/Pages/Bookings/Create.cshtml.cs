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


namespace Proiect_SalaFitness.Pages.Bookings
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
            var members = await _context.Member
                .OrderBy(m => m.FullName)
                .ToListAsync();

            MemberOptions = new SelectList(members, "ID", "FullName");

            var sessions = await _context.ClassSession
                .OrderBy(c => c.Name)
                .ToListAsync();

            ClassSessionOptions = new SelectList(sessions, "ID", "Name");

            return Page();
        }


        [BindProperty]
        public Booking Booking { get; set; } = default!;
        public SelectList MemberOptions { get; set; } = default!;
        public SelectList ClassSessionOptions { get; set; } = default!;


        
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                var members = await _context.Member
                    .OrderBy(m => m.FullName)
                    .ToListAsync();
                MemberOptions = new SelectList(members, "ID", "FullName", Booking.MemberID);

                var sessions = await _context.ClassSession
                    .OrderBy(c => c.Name)
                    .ToListAsync();
                ClassSessionOptions = new SelectList(sessions, "ID", "Name", Booking.ClassSessionID);

                return Page();
            }
            bool alreadyExists = await _context.Booking.AnyAsync(b =>
    b.MemberID == Booking.MemberID &&
    b.ClassSessionID == Booking.ClassSessionID &&
    b.BookingDate.Date == Booking.BookingDate.Date);

            if (alreadyExists)
            {
                ModelState.AddModelError("", "Acest membru este deja programat la această clasă.");

               
                var members = await _context.Member.OrderBy(m => m.FullName).ToListAsync();
                MemberOptions = new SelectList(members, "ID", "FullName", Booking.MemberID);

                var sessions = await _context.ClassSession.OrderBy(c => c.Name).ToListAsync();
                ClassSessionOptions = new SelectList(sessions, "ID", "Name", Booking.ClassSessionID);

                return Page();
            }



            _context.Booking.Add(Booking);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
