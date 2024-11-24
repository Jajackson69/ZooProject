public class Animal
{
    public int AnimalID { get; set; }
    public string Name { get; set; }
    public string Species { get; set; }
    public int Age { get; set; }
    public string Gender { get; set; }
    public string HealthStatus { get; set; }
    public string Enclosure { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Diet { get; set; }
    public DateTime EntryDate { get; set; }
    public string ReasonForEntry { get; set; }    

    public Animal(string name, string species, int age, string gender, string healthStatus,
                  string enclosure, DateTime dateOfBirth, string diet,
                  DateTime entryDate, string reasonForEntry)
    {
        Name = name;
        Species = species;
        Age = age;
        Gender = gender;
        HealthStatus = healthStatus;
        Enclosure = enclosure;
        DateOfBirth = dateOfBirth;
        Diet = diet;
        EntryDate = entryDate;
        ReasonForEntry = reasonForEntry;
    }
}
