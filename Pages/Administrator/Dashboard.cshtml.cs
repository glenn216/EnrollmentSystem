using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EnrollmentSystem.Pages;

public class DashboardModel : PageModel
{
    public void OnGet()
    {
        
    }
    public IActionResult OnPostLogout()
    {
        TempData["AuthenticationStatus"] = "false";
        Console.WriteLine(TempData["AuthenticationStatus"] as string);
        TempData.Remove("Name");
        TempData.Keep();
        return RedirectToPage("Login");
    }
    /* <!-- Code Snippets-->
    private string inputName, inputSurname;
    public void OnPostDoSomething()
    {
        inputName = Request.Form["Name"].ToString();
        inputSurname = Request.Form["Surname"].ToString();
    }

    public void DoSomething(string name, string surname)

    {
        
        Console.WriteLine($"Do something worked for {name} {surname}.");
    }
    */
}