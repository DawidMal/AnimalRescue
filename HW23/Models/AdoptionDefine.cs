using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HW23.Models
{
    public class AdoptionDefine
    {

        public DbSet<Animal> Animals { get; set; }
        public DbSet<Adopter> Adopters { get; set; }
        public DbSet<AdoptionRecord> AdoptionRecords { get; set; }
        public DbSet<Poster> Posters { get; set; }
        public DbSet<Donation> Donations { get; set; }


    }
    public class Animal
    {
        public int AnimalID { get; set; }
        public string AnimalName { get; set; }
        public string AnimalLocation { get; set; }

        public string AnimalImage { get; set; }
        public string AnimalStory { get; set; }
        public string AnimalGender { get; set; }
        public int AnimalAge { get; set; }
        public decimal AnimalWeight { get; set; }
        public string? AnimalAdoptionStatus { get; set; }
        public string AnimalBreed { get; set; }
        public string AnimalType { get; set; }
        public int? PosterID { get; set; }
        public Poster? Poster { get; set; }
        public ICollection<AdoptionRecord> AdoptionRecords { get; set; }
      



    }

    public class Adopter
    {
        public int AdopterId { get; set; }
        public string AdopterFull { get; set; }
        public string AdopterPhone { get; set; }
        public ICollection<AdoptionRecord> AdoptionRecords { get; set; }
    }

    public class AdoptionRecord
    {
        public int AdoptionId { get; set; }
        public int AdopterId { get; set; }
        public int AnimalId { get; set; }
        public DateTime? AdoptionDate { get; set; }
        public Adopter? Adopter { get; set; }
        public Animal? Animal { get; set; }
    }

    public class Poster
    {
        public int Id { get; set; }
        public string PosterName { get; set; }
        public string phone_number { get; set; }
    }

    public class Donation
    {

        public int DonationsID { get; set; }
        public decimal CurrentAmount { get; set; }
        public decimal EndAmount { get; set; }
    }
    public class PetPostViewModel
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
