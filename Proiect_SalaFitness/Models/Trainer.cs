using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SalaFitness.Models
{
    public class Trainer
    {
        public int ID { get; set; }

  

        [Display(Name = "Descriere")]
        [StringLength(500, ErrorMessage = "Descrierea poate avea maxim 500 de caractere.")]
        public string? Description { get; set; }

        [Display(Name = "Nume antrenor")]
        [Required(ErrorMessage = "Numele antrenorului este obligatoriu.")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        public ICollection<ClassSession>? ClassSessions { get; set; }
    }
}
