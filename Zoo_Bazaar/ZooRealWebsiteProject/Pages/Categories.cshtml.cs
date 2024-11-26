using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace ZooRealWebsiteProject.Pages
{
    public class CategoriesModel : PageModel
    {
        public Dictionary<string, string> Categories { get; set; }

        public void OnGet()
        {
            // Define categories and their image paths
            Categories = new Dictionary<string, string>
            {
                { "Mammals", "images/mammals-icon.jpeg" },
                { "Birds", "images/birds-icon.jpeg" },
                { "Reptiles", "images/reptiles-icon.jpeg" },
                { "Amphibians", "images/amphibians-icon.jpeg" },
                { "Fish", "images/fish-icon.jpeg" },
                { "Insects", "images/insects-icon.jpeg" },
                { "Invertebrates", "images/invertebrates-icon.jpeg" }
            };
        }
    }
}
