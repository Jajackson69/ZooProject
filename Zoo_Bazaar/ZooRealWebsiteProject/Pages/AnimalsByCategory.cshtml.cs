using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using DAL;

namespace ZooRealWebsiteProject.Pages
{
    public class AnimalsByCategoryModel : PageModel
    {
        public string Category { get; set; }
        public Dictionary<string, (string Location, string Diet)> Animals { get; set; }

        private readonly CategoryRepository _categoryRepository;

        public AnimalsByCategoryModel()
        {
            _categoryRepository = new CategoryRepository();
        }

        public IActionResult OnGet(string category)
        {
            var allCategories = _categoryRepository.GetAnimalCategoriesWithDetails();

            if (string.IsNullOrEmpty(category) || !allCategories.ContainsKey(category))
            {
                return RedirectToPage("/Categories");
            }

            Category = category;
            Animals = allCategories[category];

            return Page();
        }
    }
}
