using System.Collections.Generic;

namespace DAL
{
    public interface ICategoryRepository
    {
        Dictionary<string, Dictionary<string, (string Location, string Diet)>> GetAnimalCategoriesWithDetails();
    }
}
