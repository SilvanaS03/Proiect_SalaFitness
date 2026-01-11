using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalaFitness.Models
{
    public class ClassSession
    {
        public int ID { get; set; }

        [Display(Name = "Nume clasă")]
        [Required(ErrorMessage = "Numele este obligatoriu.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Tip")]
        [Required(ErrorMessage = "Tipul este obligatoriu.")]
        [StringLength(50)]
        public string Type { get; set; } = string.Empty;

        [Display(Name = "Preț")]
        [Column(TypeName = "decimal(8,2)")]
        [Range(0, 999999.99, ErrorMessage = "Preț invalid.")]
        public decimal Price { get; set; }

        [Display(Name = "Data și ora")]
        [DataType(DataType.DateTime)]
        public DateTime ScheduledAt { get; set; }

        [Display(Name = "Antrenor")]
        public int? TrainerID { get; set; }

        public Trainer? Trainer { get; set; }

    }
}

