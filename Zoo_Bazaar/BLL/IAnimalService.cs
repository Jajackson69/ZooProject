using System;
using System.Collections.Generic;
using System.Data;

namespace BLL
{
    public interface IAnimalService
    {
        void AddAnimal(string name, string species, int age, string healthStatus, string enclosure, DateTime dateOfBirth, string diet, DateTime entryDate, string reasonForEntry);
        void DeleteAnimal(int AnimalId, string deletionReason);
        DataTable LoadAnimals();
        DataTable LoadDeletedAnimals();
        void UpdateAnimal(int animalId, string name, string species, int age, string healthStatus, string enclosure, DateTime dateOfBirth, string diet, DateTime entryDate, string reasonForEntry);
        void UpdateDeletedAnimal(int animalId, string name, string species, int age, string healthStatus, string enclosure, DateTime dateOfBirth, string diet, DateTime entryDate, DateTime deletionDate, string deletionReason);
        Dictionary<string, Dictionary<string, (string Location, string Diet)>> GetAnimalCategoriesWithDetails();
        Dictionary<string, (string Location, string Diet)> GetAnimalSpeciesWithDetails(string category);
        string GetAnimalLocation(string animalName);
        string GetAnimalDiet(string animalName);
    }
}
