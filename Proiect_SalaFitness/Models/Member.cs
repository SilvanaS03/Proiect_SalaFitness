using System;
using System.ComponentModel.DataAnnotations;

namespace Proiect_SalaFitness.Models
{
    public class Member
    {
        public int ID { get; set; }

        [Display(Name = "Nume complet")]
        [Required(ErrorMessage = "Numele este obligatoriu.")]
        [StringLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Email")]
        [Required(ErrorMessage = "Emailul este obligatoriu.")]
        [EmailAddress(ErrorMessage = "Email invalid.")]
        public string Email { get; set; } = string.Empty;


        [Display(Name = "Telefon")]
        [StringLength(20)]
        public string? Phone { get; set; }

        [Display(Name = "Data înscrierii")]
        public DateTime JoinDate { get; set; } = DateTime.Now;

        [Display(Name = "Abonament")]
        public int? MembershipPlanID { get; set; }
        public MembershipPlan? MembershipPlan { get; set; }
    }
}

