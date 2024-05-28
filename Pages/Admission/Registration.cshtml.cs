using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EnrollmentSystem.Pages
{
    public class RegistrationModel : PageModel
    {
        public void OnGet()
        {

        }
        
        public IActionResult OnPost()
        {
            string enrolleeType = Request.Form["enrolleetype"];
            string preferredBranch = Request.Form["branch"];
            
            if (enrolleeType == "new")
            {
               // return RedirectToPage("PersonalInformation", new { enrolleeType, preferredBranch });
               return RedirectToPage("PersonalInformation");
            }
            else if (enrolleeType == "existing")
            {
                return RedirectToPage("Existing");
            }
            else
            {
                return RedirectToPage("Error");
            }
        }
    }
}