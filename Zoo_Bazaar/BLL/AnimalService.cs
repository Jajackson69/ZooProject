using DAL;
using System;
using System.Collections.Generic;
using System.Data;

namespace BLL
{
    public class AnimalService : IAnimalService
    {
        private readonly IAnimalRepository animalRepo;
        private readonly ICategoryRepository categoryRepo;

       
        public AnimalService(IAnimalRepository animalRepository, ICategoryRepository categoryRepository)
        {
            animalRepo = animalRepository;
            categoryRepo = categoryRepository;
        }

        public void AddAnimal(string name, string species, int age, string healthStatus, string enclosure, DateTime dateOfBirth, string diet, DateTime entryDate, string reasonForEntry)
        {
            animalRepo.AddAnimal(name, species, age, healthStatus, enclosure, dateOfBirth, diet, entryDate, reasonForEntry);
        }

        public void DeleteAnimal(int animalId, string deletionReason)
        {
            animalRepo.DeleteAnimal(animalId, deletionReason); 
        }



        public DataTable LoadAnimals()
        {
            return animalRepo.LoadAnimals();
        }

        public DataTable LoadDeletedAnimals()
        {
            return animalRepo.LoadDeletedAnimals();
        }

        public void UpdateAnimal(int animalId, string name, string species, int age, string healthStatus, string enclosure, DateTime dateOfBirth, string diet, DateTime entryDate, string reasonForEntry)
        {
            animalRepo.UpdateAnimal(animalId, name, species, age, healthStatus, enclosure, dateOfBirth, diet, entryDate, reasonForEntry);
        }

        public void UpdateDeletedAnimal(int animalId, string name, string species, int age, string healthStatus, string enclosure, DateTime dateOfBirth, string diet, DateTime entryDate, DateTime deletionDate, string deletionReason)
        {
            animalRepo.UpdateDeletedAnimal(animalId, name, species, age, healthStatus, enclosure, dateOfBirth, diet, entryDate, deletionDate, deletionReason);
        }
        // method to get categories with locations and diets
        public Dictionary<string, Dictionary<string, (string Location, string Diet)>> GetAnimalCategoriesWithDetails()
        {
            return categoryRepo.GetAnimalCategoriesWithDetails();
        }

        // method to get animal species with location and diet
        public Dictionary<string, (string Location, string Diet)> GetAnimalSpeciesWithDetails(string category)
        {
            return GetAnimalCategoriesWithDetails().TryGetValue(category, out var speciesWithDetails) ? speciesWithDetails : new Dictionary<string, (string, string)>();
        }

        public string GetAnimalLocation(string animalName)
        {
            foreach (var category in GetAnimalCategoriesWithDetails())
            {
                if (category.Value.TryGetValue(animalName, out var details))
                {
                    return details.Location; // Return location if found
                }
            }
            return null; // do nothing if not found
        }

        //filter system search get animal by species
        //filter system search get animal by name
        //filter system search get animal by Location
        public string GetAnimalDiet(string animalName)
        {
            foreach (var category in GetAnimalCategoriesWithDetails())
            {
                if (category.Value.TryGetValue(animalName, out var details))
                {
                    return details.Diet; // return diet if found
                }
            }
            return null; // do nothing if not found
        }
    }
}
