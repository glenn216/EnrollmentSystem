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
            
            if (enrolleeType == "new")
            {
               return RedirectToPage("PersonalInformation");
            }
            else if (enrolleeType == "existing")
            {
                return RedirectToPage("Renewal");
            }
            else
            {
                return RedirectToPage("Error");
            }
        }
    }
}