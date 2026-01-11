using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Proiect_SalaFitness.Areas.Identity.Data;

namespace Proiect_SalaFitness.Data
{
    public class ApplicationDbContext : IdentityDbContext<Proiect_SalaFitnessUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
    }
}



