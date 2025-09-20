using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HW23.Models
{
    public class AnimalModel
    {
       
            // Define properties here
            public string AnimalName { get; set; }
            public int AnimalAge { get; set; }
            public double AnimalWeight { get; set; }
            public string AnimalType { get; set; }
            public string AnimalBreed { get; set; }
            public string AnimalGender { get; set; }
        public string AnimalAdoptionStatus { get; set; }

        public AnimalModel()
        {
            // Set the default value for AnimalAdoptionStatus to "Available"
            AnimalAdoptionStatus = "Available";
        }
        public string AnimalStory { get; set; }
        public string AnimalLocation { get; set; }
            public int PosterID { get; set; }
       
            public IFormFile AnimalImage { get; set; }

        public string PosterName { get; set; }
        public string PosterPhone { get; set; }
        public int SelectedAdopterId { get; set; }
        public List<SelectListItem> AdopterNames { get; set; }

        // Dropdown for adopter cellphone numbers
        public int SelectedAdopterPhoneId { get; set; }
        public List<SelectListItem> AdopterPhones { get; set; }

        [Display(Name = "Poster ID")]
        public int? PosterId { get; set; }

    }
}
