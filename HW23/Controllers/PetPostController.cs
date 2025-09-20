using HW23.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HW23.Controllers
{
    public class PetPostController : Controller
    {
        private readonly AnimalDbContext _context;

        public PetPostController(AnimalDbContext context)
        {
            _context = context;
        }
        public IActionResult PostPets()
        {


            // Optionally, you can populate adopter data if needed
            // viewModel.AdopterFullName = "John Doe";
            // viewModel.AdopterCellphone = "123-456-7890";

            return View();
        }
    }
        
}