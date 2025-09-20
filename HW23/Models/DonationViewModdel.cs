using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace HW23.Models
{
    public class DonationsViewModel
    {
        [Required(ErrorMessage = "Please select an adopter name.")]
        [Display(Name = "Adopter Name")]
        public int SelectedAdopterName { get; set; }

        [Required(ErrorMessage = "Please select an adopter phone number.")]
        [Display(Name = "Adopter Phone Number")]
        public int SelectedAdopterPhone { get; set; }

        [Required(ErrorMessage = "Please enter a donation amount.")]
        [Range(1, double.MaxValue, ErrorMessage = "Donation amount must be greater than 0.")]
        [Display(Name = "Donation Amount")]
        public decimal DonationAmount { get; set; }

        public decimal CurrentAmount { get; set; }
        public decimal EndAmount { get; set; }

        // SelectList for adopter names
        public int SelectedAdopterId { get; set; }
        public List<SelectListItem> AdopterNames { get; set; }

        // Dropdown for adopter cellphone numbers
        public int SelectedAdopterPhoneId { get; set; }
        public List<SelectListItem> AdopterPhones { get; set; }
    }
}
