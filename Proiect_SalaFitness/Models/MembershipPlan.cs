using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proiect_SalaFitness.Models
{
    public class MembershipPlan
    {
        public int ID { get; set; }

        [Display(Name = "Denumire abonament")]
        [Required(ErrorMessage = "Denumirea este obligatorie.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Preț lunar")]
        [Range(0, 999999.99, ErrorMessage = "Preț invalid.")]

   
        public decimal MonthlyPrice { get; set; }
       

        [Display(Name = "Durată (luni)")]
        [Range(1, 60, ErrorMessage = "Durata trebuie între 1 și 60 luni.")]
        public int DurationMonths { get; set; }

        public ICollection<Member>? Members { get; set; }
    }
}

