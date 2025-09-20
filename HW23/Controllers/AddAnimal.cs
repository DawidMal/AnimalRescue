using HW23.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HW23.Controllers
{
    public class AddAnimal : Controller
    {
        private readonly AnimalDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public AddAnimal(AnimalDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Post()
        {
            // Populate the ViewBag with SelectList items
            ViewBag.PetTypes = GetPetTypes();
            ViewBag.Breeds = GetBreeds();
            ViewBag.Genders = GetGenders();
            ViewBag.Locations = GetLocations();
            // Fetch Poster names and Poster phones for dropdowns
            var posterNames = GetPosterNames2();
            var posterPhones = GetPosterPhones2();

            // Create view bag entries for PosterName and PosterPhone dropdowns
            ViewBag.PosterNames = posterNames;
            ViewBag.PosterPhones = posterPhones;
            return View();
        }
        private List<SelectListItem> GetPosterNames2()
        {
            // Replace this with your logic to get Poster names from your database or other sources
            var posterNames = _context.Posters.Select(p => p.PosterName).Distinct().ToList();
            var selectList = posterNames.Select(name => new SelectListItem
            {
                Text = name,
                Value = name
            }).ToList();
            return selectList;
        }

        private List<SelectListItem> GetPosterPhones2()
        {
            // Replace this with your logic to get Poster phones from your database or other sources
            var posterPhones = _context.Posters.Select(p => p.phone_number).Distinct().ToList();
            var selectList = posterPhones.Select(phone => new SelectListItem
            {
                Text = phone,
                Value = phone
            }).ToList();
            return selectList;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Post(AnimalModel viewModel, IFormFile AnimalImage)
        {

            if (ModelState.IsValid)
            {
                // Save the uploaded animal image to wwwroot/images

                // Retrieve the PosterID based on the selected PosterName
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "css", "animal-images");
                var selectedPoster = _context.Posters.FirstOrDefault(p => p.PosterName == viewModel.PosterName);
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                string uniqueFileName = "pet.jpeg"; // Default file name if no image is provided

                if (AnimalImage != null)
                {
                     uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(AnimalImage.FileName);
                    var filePath = Path.Combine(folderPath, uniqueFileName);

                    // Save the uploaded image to the specified folder
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        AnimalImage.CopyTo(stream);
                    }
                }
                if (selectedPoster != null)
                {
                    // Create a new Animal object and populate its properties
                    var animal = new Animal
                    {
                        AnimalName = viewModel.AnimalName,
                        AnimalAge = viewModel.AnimalAge,
                        AnimalWeight = ((decimal)(viewModel.AnimalWeight)),
                        AnimalType = viewModel.AnimalType,
                        AnimalBreed = viewModel.AnimalBreed,
                        AnimalGender = viewModel.AnimalGender,
                        AnimalLocation = viewModel.AnimalLocation,
                        AnimalStory = viewModel.AnimalStory,
                        PosterID = selectedPoster.Id, // Assign the PosterID from the selectedPoster
                        AnimalImage = uniqueFileName,
                         AnimalAdoptionStatus = viewModel.AnimalAdoptionStatus
                    };

                    // Save the new animal to the database
                    _context.Animals.Add(animal);
                    _context.SaveChanges();

                    return RedirectToAction("Index", "Home"); // Redirect to the home page after adding
                }
            }

            // If the model state is not valid or PosterName is not found, redisplay the form
            ViewBag.PetTypes = GetPetTypes();
            ViewBag.Breeds = GetBreeds();
            ViewBag.Genders = GetGenders();
            ViewBag.Locations = GetLocations();
            var posterNames = GetPosterNames2();
            var posterPhones = GetPosterPhones2();

            // Create view bag entries for PosterName and PosterPhone dropdowns
            ViewBag.PosterNames = posterNames;
            ViewBag.PosterPhones = posterPhones;

            return View(viewModel);
        }

        private SelectList GetAdopterNames()
        {
            var adopterNames = _context.Adopters.Select(a => new { a.AdopterId, a.AdopterFull }).ToList();
            return new SelectList(adopterNames, "AdopterId", "AdopterFull");
        }

        public IActionResult GetPosterPhones(string posterName)
        {
            var posterPhones = _context.Posters
                .Where(p => p.PosterName == posterName)
                .Select(p => p.phone_number)
                .Distinct()
                .ToList();

            return Json(posterPhones);
        }

        private SelectList GetAllPosterPhones()
        {
            var posterPhones = _context.Posters.Select(p => p.phone_number).Distinct().ToList();
            return new SelectList(posterPhones);
        }
        private SelectList GetPetTypes()
        {
         
            var petTypes = _context.Animals.Select(a => a.AnimalType).Distinct().ToList();
            return new SelectList(petTypes);
        }

        private SelectList GetBreeds()
        {
            var breeds = _context.Animals.Select(a => a.AnimalBreed).Distinct().ToList();
            return new SelectList(breeds);
        }

        private SelectList GetGenders()
        {
            var genders = _context.Animals.Select(a => a.AnimalGender).Distinct().ToList();
            return new SelectList(genders);
        }

        private SelectList GetLocations()
        {
            var locations = _context.Animals.Select(a => a.AnimalLocation).Distinct().ToList();
            return new SelectList(locations);
        }
        private SelectList GetPosterNames()
        {
            var posterNames = _context.Posters.Select(p => p.PosterName).Distinct().ToList();
            return new SelectList(posterNames);
        }

        private SelectList GetPosterPhone()
        {
            var posterPhone = _context.Posters.Select(p => p.phone_number).Distinct().ToList();
            return new SelectList(posterPhone);
        }


    }

}
