using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BreedingService : IBreedingService
    {
        private readonly IBreedingRepository breedingRepo;


        public BreedingService(IBreedingRepository breedingRepository)
        {
            breedingRepo = breedingRepository;
            
        }
        public DataTable GetDistinctSpecies()
        { return breedingRepo.GetDistinctSpecies(); }
        public DataTable GetFemaleAnimalsBySpecies(string species)
        { return breedingRepo.GetFemaleAnimalsBySpecies(species); }
        public DataTable GetMaleAnimalsBySpecies(string species)
        { return breedingRepo.GetMaleAnimalsBySpecies(species); }
        public void InsertParentChildRelationship(int parent1Id, int parent2Id, string parent1Name, string parent2Name, int childId, string childName)
        { breedingRepo.InsertParentChildRelationship(parent1Id,parent2Id,parent1Name,parent2Name,childId,childName); }
        public int InsertNewAnimal(string childName, string species, int age, string gender, string healthStatus, string enclosure, string diet, DateTime dateOfBirth, DateTime entryDate, string reasonForEntry)
        { return breedingRepo.InsertNewAnimal(childName, species, age, gender, healthStatus, enclosure, diet, dateOfBirth, entryDate, reasonForEntry); }
        public DataTable ShowChildren()
        { return breedingRepo.ShowChildren(); }
        public void DeleteParentChildRelationship(int childId)
        { breedingRepo.DeleteParentChildRelationship(childId); }
    }
}
