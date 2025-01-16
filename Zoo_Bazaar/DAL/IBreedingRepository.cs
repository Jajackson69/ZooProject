using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public interface IBreedingRepository
    {
        DataTable ShowChildren();
        DataTable GetDistinctSpecies();
        DataTable GetFemaleAnimalsBySpecies(string species);
        DataTable GetMaleAnimalsBySpecies(string species);
        void InsertParentChildRelationship(int parent1Id, int parent2Id, string parent1Name, string parent2Name, int childId, string childName);
        int InsertNewAnimal(string childName, string species, int age, string gender, string healthStatus, string enclosure, string diet, DateTime dateOfBirth, DateTime entryDate, string reasonForEntry);
        void DeleteParentChildRelationship(int childId);
    }
}
