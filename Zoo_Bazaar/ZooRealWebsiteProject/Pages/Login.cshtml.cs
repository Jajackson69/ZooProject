using BLL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shared;
using System.ComponentModel.DataAnnotations;

public class LoginModel : PageModel
{
    [BindProperty]
    [Required(ErrorMessage = "Username is required.")]
    public string Username { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Password is required.")]
    public string Password { get; set; }

    private readonly IUserService _userService;

    public LoginModel(IUserService userService)
    {
        _userService = userService;
    }

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        
        LoginStatus loginStatus = _userService.CheckWebLogin(Username, Password);

        if (loginStatus == LoginStatus.Success)
        {
            // Login successful, set the session and redirect
            HttpContext.Session.SetString("Username", Username);
            return RedirectToPage("/Index");
        }

        // Handle invalid login attempts
        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
        return Page();
    }

    public IActionResult OnGetLogout()
    {
        HttpContext.Session.Clear(); 
        return RedirectToPage("/Index");
    }

}
