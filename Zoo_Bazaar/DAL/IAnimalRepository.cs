using System;
using System.Data;

namespace DAL
{
    public interface IAnimalRepository
    {
        void AddAnimal(string name, string species, int age, string gender, string healthStatus, string enclosure, DateTime dateOfBirth, string diet, DateTime entryDate, string reasonForEntry);
        DataTable LoadAnimals();
        DataTable LoadDeletedAnimals();
        void UpdateAnimal(int animalId, string healthStatus, string enclosure);
        void UpdateDeletedAnimal(int animalId, string healthStatus, string enclosure);
        string GetAnimalLocation(string animalName);
        string GetAnimalDiet(string animalName);
        void DeleteAnimal(int animalId, string deletionReason);
        void LogUpdate(int employeeId, string section, string updateInfo);

        int GetTotalAnimals();
    }
}
