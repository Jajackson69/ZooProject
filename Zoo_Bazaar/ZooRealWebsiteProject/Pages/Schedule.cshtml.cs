using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace ZooRealWebsiteProject.Pages
{
    [Authorize]
    public class ScheduleModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
