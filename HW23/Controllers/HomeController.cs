using HW23.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Hosting;
using Newtonsoft.Json;

namespace HW23.Controllers
{
    public class HomeController : Controller
    {

        private readonly AnimalDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public HomeController(AnimalDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            // Retrieve the donation record from the database
            var donation = _context.Donations.FirstOrDefault();
            if (donation == null)
            {
                // Create a new donation record if it doesn't exist
                donation = new Donation { CurrentAmount = 0, EndAmount = 1000 };
                _context.Donations.Add(donation);
                _context.SaveChanges();
            }

            return View(donation);
        }
        public IActionResult Display()
        {
            var animals = _context.Animals
                .Include(a => a.Poster) // Include related poster information if needed
                .ToList();

            return View(animals);
        }
        public IActionResult HomeP()
        {
            var adoptionRecords = _context.AdoptionRecords
            .Include(ar => ar.Animal)
            .Include(ar => ar.Adopter)
            .ToList();

            return View(adoptionRecords);
        }
        public IActionResult Donation()
        {
            // Retrieve the donation record with Id 1 from the database
            var donation = _context.Donations.FirstOrDefault(d => d.DonationsID == 1);

            if (donation == null)
            {
                // Create a new donation record with Id 1 if it doesn't exist
                donation = new Donation { CurrentAmount = 0, EndAmount = 1000 }; // Set goal amount and goal reached
                _context.Donations.Add(donation);
                _context.SaveChanges();
            }

            // Fetch adopter names and phones
            var adopterNames = ANames();
            var adopterPhones = APhones();

            // Create a view model to hold the data
            var viewModel = new DonationsViewModel
            {
                CurrentAmount = donation.CurrentAmount,
                EndAmount = donation.EndAmount,
                AdopterNames = adopterNames,
                AdopterPhones = adopterPhones
            };
            // Serialize adopter names and phone numbers to JSON
            var adoptersJson = JsonConvert.SerializeObject(viewModel.AdopterNames);
            var phonesJson = JsonConvert.SerializeObject(viewModel.AdopterPhones);

            ViewBag.AdopterNamesJson = adoptersJson;
            ViewBag.AdopterPhonesJson = phonesJson;


            return View(viewModel);

        }

        private List<SelectListItem> ANames()
        {
            // Replace this with your logic to get adopter names from your database or other sources
            var adopterNames = _context.Adopters.Select(a => new SelectListItem
            {
                Value = a.AdopterId.ToString(),
                Text = a.AdopterFull
            }).ToList();

            return adopterNames;
        }

        private List<SelectListItem> APhones()
        {
            // Replace this with your logic to get adopter cellphone numbers from your database or other sources
            var adopterPhones = _context.Adopters.Select(a => new SelectListItem
            {
                Value = a.AdopterId.ToString(),
                Text = a.AdopterPhone
            }).ToList();

            return adopterPhones;
        }
        [HttpPost]
        public IActionResult Donate(decimal donatedAmount)
        {
            // Retrieve the donation record with Id 1 from the database
            var donation = _context.Donations.FirstOrDefault(d => d.DonationsID == 1);

            if (donation != null)
            {
                // Update the current amount
                donation.CurrentAmount += donatedAmount;

                // Check if the goal has been reached
                if (donation.CurrentAmount >= donation.EndAmount)
                {
                    donation.CurrentAmount += donatedAmount;
                    _context.SaveChanges();
                }

                _context.SaveChanges();
            }

            return RedirectToAction("Donation");
        }
        private decimal GetEndAmountFromDatabase()
        {
            // Replace this with your actual Entity Framework query to fetch the end donation amount
            decimal endAmount = _context.Donations
                .OrderByDescending(d => d.DonationsID)
                .Select(d => d.EndAmount)
                .FirstOrDefault();

            return endAmount;
        }
        private decimal GetCurrentDonationAmount()
        {
            // Replace this with your actual Entity Framework query to fetch the current donation amount
            decimal currentAmount = _context.Donations
                .OrderByDescending(d => d.DonationsID)
                .Select(d => d.CurrentAmount)
                .FirstOrDefault();

            return currentAmount;
        }



        // Helper method to fetch adopter names from your database or other sources

        // Helper method to fetch the current donation amount
        private decimal GetDonationAmount()
        {
            // Replace this with your logic to fetch the current donation amount
            return 0; // Change this to your actual logic
        }

        // Helper method to fetch the end donation amount (if it's not a constant)
        private decimal GetEndAmount()
        {
            var EndAmmount = _context.Donations.Select(p => p.EndAmount).Distinct().ToList();
            return 1000;
        }

        // Helper method to update the donation amount in your database
        private void UpdateDonationAmount(string adopterName, string adopterPhone, decimal donationAmount)
        {
            // Replace this with your logic to update the donation amount
            // You can use adopterName, adopterPhone, and donationAmount to update the record
        }








        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Pets()
        {
            var pets = _context.Animals
             .Include(a => a.Poster)
             .ToList();
            return View(pets);
        }

        public IActionResult SearchPets(string animalType, string animalLocation, string animalBreed)
        {
            var query = _context.Animals
        .Include(a => a.Poster)
        .AsQueryable();

            // Fetch distinct values for dropdowns without filtering
            var distinctTypes = _context.Animals.Select(a => a.AnimalType).Distinct().ToList();
            var distinctLocations = _context.Animals.Select(a => a.AnimalLocation).Distinct().ToList();
            var distinctBreeds = _context.Animals.Select(a => a.AnimalBreed).Distinct().ToList();

            ViewBag.AnimalTypes = new SelectList(distinctTypes);
            ViewBag.AnimalLocations = new SelectList(distinctLocations);
            ViewBag.AnimalBreeds = new SelectList(distinctBreeds);
            if (!string.IsNullOrEmpty(animalType))
            {
                query = query.Where(a => a.AnimalType == animalType);
            }

            if (!string.IsNullOrEmpty(animalLocation))
            {
                query = query.Where(a => a.AnimalLocation == animalLocation);
            }

            if (!string.IsNullOrEmpty(animalBreed))
            {
                query = query.Where(a => a.AnimalBreed == animalBreed);
            }

            var pets = query.ToList();

            return View("Pets", pets);
        }

        public IActionResult Adopt(int id)
        {
            // Retrieve the details of the selected animal based on its ID
            var animal = _context.Animals
                .Include(a => a.Poster)
                .FirstOrDefault(a => a.AnimalID == id);

            if (animal == null)
            {
                // Handle the case where the animal is not found
                return NotFound();
            }

            // Retrieve a list of adopters with their names and cellphone numbers
            var adopters = _context.Adopters.ToList();

            // Create a SelectList for adopter names
            var adopterNames = new SelectList(adopters, "AdopterId", "AdopterFull");

            // Pass the animal and adopter names SelectList to the view
            ViewBag.AdopterNames = adopterNames;

            return View(animal);
        }


        public IActionResult GetPosterPhone3(string posterName)
            {
            var posterId = _context.Posters
         .Where(p => p.PosterName == posterName)
         .Select(p => p.Id)
         .FirstOrDefault();

            // Return the Poster ID as JSON
            return Json(posterId);
        }





        public IActionResult GetAdopterPhone(int id)
        {
            var adopter = _context.Adopters.FirstOrDefault(a => a.AdopterId == id);

            if (adopter != null)
            {
                return Json(adopter.AdopterPhone); // Return the phone number as JSON
            }

            return Json("");
        }

        public IActionResult SubmitAdoption(int animalId, int adopterId)
        {
            // Find the selected animal and adopter
            var animal = _context.Animals.FirstOrDefault(a => a.AnimalID == animalId);
            var adopter = _context.Adopters.FirstOrDefault(a => a.AdopterId == adopterId);

            if (animal == null || adopter == null)
            {
                // Handle the case where the animal or adopter is not found
                return NotFound();
            }

            // Create a new AdoptionRecord entry
            var adoptionRecord = new AdoptionRecord
            {
                AnimalId = animalId,
                AdopterId = adopterId,
                AdoptionDate = DateTime.Now // You can adjust the adoption date as needed
            };

            // Update the animal's adoption status to 'Unavailable'
            animal.AnimalAdoptionStatus = "Unavailable";

            // Add the adoption record to the database
            _context.AdoptionRecords.Add(adoptionRecord);

            // Save changes to the database
            _context.SaveChanges();

            return RedirectToAction("Index"); // Redirect to the pet listing after adoption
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
            var viewModel = new AnimalModel();
            // Create view bag entries for PosterName and PosterPhone dropdowns
            ViewBag.PosterNames = new SelectList(posterNames);
            ViewBag.PosterPhones = new SelectList(posterPhones);
            return View(viewModel);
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
                     uniqueFileName = Path.GetFileName(AnimalImage.FileName);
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
            // Replace with your logic to get pet types from your database or other sources
            var petTypes = _context.Animals.Select(a => a.AnimalType).Distinct().ToList();
            return new SelectList(petTypes);
        }

        private SelectList GetBreeds()
        {
            // Replace with your logic to get breeds from your database or other sources
            var breeds = _context.Animals.Select(a => a.AnimalBreed).Distinct().ToList();
            return new SelectList(breeds);
        }

        private SelectList GetGenders()
        {
            // Replace with your logic to get genders from your database or other sources
            var genders = _context.Animals.Select(a => a.AnimalGender).Distinct().ToList();
            return new SelectList(genders);
        }

        private SelectList GetLocations()
        {
            // Replace with your logic to get locations from your database or other sources
            var locations = _context.Animals.Select(a => a.AnimalLocation).Distinct().ToList();
            return new SelectList(locations);
        }
        private SelectList GetPosterNames()
        {
            // Replace with your logic to get Poster names from your database or other sources
            var posterNames = _context.Posters.Select(p => p.PosterName).Distinct().ToList();
            return new SelectList(posterNames);
        }

        private SelectList GetPosterPhone()
        {
            // Replace with your logic to get Poster names from your database or other sources
            var posterPhone = _context.Posters.Select(p => p.phone_number).Distinct().ToList();
            return new SelectList(posterPhone);
        }


    }
}