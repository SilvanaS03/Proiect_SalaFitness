using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SalaFitness.Models;

namespace Proiect_SalaFitness.Data
{
    public class Proiect_SalaFitnessContext : DbContext
    {
        public Proiect_SalaFitnessContext (DbContextOptions<Proiect_SalaFitnessContext> options)
            : base(options)
        {
        }

        public DbSet<SalaFitness.Models.ClassSession> ClassSession { get; set; } = default!;
        public DbSet<SalaFitness.Models.Trainer> Trainer { get; set; } = default!;
        public DbSet<Proiect_SalaFitness.Models.MembershipPlan> MembershipPlan { get; set; } = default!;
        public DbSet<Proiect_SalaFitness.Models.Member> Member { get; set; } = default!;
        public DbSet<Proiect_SalaFitness.Models.Booking> Booking { get; set; } = default!;


    }
}
