using System;
using System.Data;

namespace DAL
{
    public interface IAnimalRepository
    {
        void AddAnimal(string name, string species, int age, string healthStatus, string enclosure, DateTime dateOfBirth, string diet, DateTime entryDate, string reasonForEntry);
        DataTable LoadAnimals();
        DataTable LoadDeletedAnimals();
        void UpdateAnimal(int animalId, string name, string species, int age, string healthStatus, string location, DateTime dateOfBirth, string diet, DateTime entryDate, string reasonForEntry);
        void UpdateDeletedAnimal(int animalId, string name, string species, int age, string healthStatus, string enclosure, DateTime dateOfBirth, string diet, DateTime entryDate, DateTime deletionDate, string deletionReason);
        string GetAnimalLocation(string animalName);
        string GetAnimalDiet(string animalName);
        void DeleteAnimal(int animalId, string deletionReason);

    }
}
