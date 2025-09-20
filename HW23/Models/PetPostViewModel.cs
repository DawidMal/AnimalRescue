using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace HW23.Models
{
    public class PetPostView
    {
        [Required(ErrorMessage = "The Name field is required.")]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "The Age field is required.")]
        [Display(Name = "Age")]
        public int Age { get; set; }

        [Required(ErrorMessage = "The Weight field is required.")]
        [Display(Name = "Weight")]
        public decimal Weight { get; set; }

        [Required(ErrorMessage = "The Type field is required.")]
        [Display(Name = "Type")]
        public string Type { get; set; }

        [Required(ErrorMessage = "The Breed field is required.")]
        [Display(Name = "Breed")]
        public string Breed { get; set; }

        [Required(ErrorMessage = "The Gender field is required.")]
        [Display(Name = "Gender")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "The Location field is required.")]
        [Display(Name = "Location")]
        public string Location { get; set; }

        [Display(Name = "Adopter Full Name")]
        public string AdopterFullName { get; set; }

        [Display(Name = "Adopter Cellphone")]
        public string AdopterCellphone { get; set; }

        [Display(Name = "Adopter")]
        public int? AdopterId { get; set; } // This will be used to store the selected adopter's ID

        [Display(Name = "Adopter Names")]
        public int? AdopterNames { get; set; }
        public SelectList TypeList { get; set; }
        public SelectList BreedList { get; set; }
        public SelectList GenderList { get; set; }
        public SelectList LocationList { get; set; }
    }
}
