using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EnrollmentSystem.Pages;

public class AdministratorModel : PageModel
{
   public async Task<IActionResult> OnGet()
   {
       if (TempData.ContainsKey("AuthenticationStatus") == true)
       {
           return RedirectToPage("/Administrator/Applicants");
       }
       else
       {
           return RedirectToPage("/Administrator/Login");
       }
   }
}