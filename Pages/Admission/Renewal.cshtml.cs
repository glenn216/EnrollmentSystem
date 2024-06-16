using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace EnrollmentSystem.Pages;

public class RenewalModel : PageModel
{
    [BindProperty] public long StudentID { get; set; }
    [BindProperty] public int LevelID { get; set; }
    [BindProperty] public string SchoolYear { get; set; }
    public string RegistrationDate { get; set; }
    public async Task<IActionResult> OnPost()
    {
        // Grade Level and School Year
        LevelID = Convert.ToInt32(Request.Form["inputYearLevel"]);
        SchoolYear = Request.Form["inputSchoolYear"];
        RegistrationDate = DateTime.Now.ToString("yyyy-MM-dd");
        
        // Personal Information
        StudentID = Convert.ToInt64(Request.Form["inputStudentID"]);
        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            con.Open();
            new Insert().Registration(con, StudentID, RegistrationDate, LevelID, SchoolYear, _Student.Classification.Old);
            if (new Retrieve().isRegistrationExisting(con, StudentID, RegistrationDate, LevelID, SchoolYear) == true)
            {
                return RedirectToPage("Success");
            }
            else
            {
                return RedirectToPage("Error");
            }
        }
    }
}