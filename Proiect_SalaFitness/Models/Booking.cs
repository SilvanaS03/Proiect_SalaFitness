using SalaFitness.Models;
using System;
using System.ComponentModel.DataAnnotations;

namespace Proiect_SalaFitness.Models
{
    public class Booking
    {
        public int ID { get; set; }

        [Display(Name = "Membru")]
        [Required(ErrorMessage = "Membrul este obligatoriu.")]
        public int MemberID { get; set; }
        public Member? Member { get; set; }

        [Display(Name = "Clasă")]
        [Required(ErrorMessage = "Clasa este obligatorie.")]
        public int ClassSessionID { get; set; }
        public ClassSession? ClassSession { get; set; }

        [Display(Name = "Data programării")]
        [Required(ErrorMessage = "Data programării este obligatorie.")]
        [DataType(DataType.Date)]
        public DateTime BookingDate { get; set; }

    }
}

