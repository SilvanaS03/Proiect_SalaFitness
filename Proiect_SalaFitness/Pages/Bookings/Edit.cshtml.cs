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


namespace Proiect_SalaFitness.Pages.Bookings
{
    public class EditModel : PageModel
    {
        private readonly Proiect_SalaFitness.Data.Proiect_SalaFitnessContext _context;

        public EditModel(Proiect_SalaFitness.Data.Proiect_SalaFitnessContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Booking Booking { get; set; } = default!;
        public SelectList MemberOptions { get; set; } = default!;
        public SelectList ClassSessionOptions { get; set; } = default!;


        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking =  await _context.Booking.FirstOrDefaultAsync(m => m.ID == id);
            var members = await _context.Member
    .OrderBy(m => m.FullName)
    .ToListAsync();
            MemberOptions = new SelectList(members, "ID", "FullName", Booking.MemberID);

            var sessions = await _context.ClassSession
                .OrderBy(c => c.Name)
                .ToListAsync();
            ClassSessionOptions = new SelectList(sessions, "ID", "Name", Booking.ClassSessionID);

            if (booking == null)
            {
                return NotFound();
            }
            Booking = booking;
           ViewData["ClassSessionID"] = new SelectList(_context.ClassSession, "ID", "Name");
           ViewData["MemberID"] = new SelectList(_context.Member, "ID", "FullName");
            return Page();
        }

        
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


            _context.Attach(Booking).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookingExists(Booking.ID))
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

        private bool BookingExists(int id)
        {
            return _context.Booking.Any(e => e.ID == id);
        }
    }
}
