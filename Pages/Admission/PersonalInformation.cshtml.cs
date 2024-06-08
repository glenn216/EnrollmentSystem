using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace EnrollmentSystem.Pages;

public class PersonalInformationModel : PageModel
{
    [BindProperty] public string Course { get; set; }
    [BindProperty] public string YearLevel { get; set; }
    [BindProperty] public string EnrollmentClassification { get; set; }
    [BindProperty] public string SchoolYear { get; set; }
    [BindProperty] public string Term { get; set; }
    [BindProperty] public string userType { get; set; }
    [BindProperty] public int UserTypeID { get; set; }
    
    [BindProperty] public string FirstName { get; set; }
    [BindProperty] public string MiddleName { get; set; }
    [BindProperty] public string LastName { get; set; }
    [BindProperty] public string Gender { get; set; }
    [BindProperty] public string Status { get; set; }
    [BindProperty] public string Citizenship { get; set; }

    [BindProperty, DisplayFormat(DataFormatString = "{0:MM-dd-yyyy}", ApplyFormatInEditMode = true)]
    public string Birthday { get; set; }
    [BindProperty] public string Birthplace { get; set; }
    [BindProperty] public string Religion { get; set; }
    
    [BindProperty] public string Street { get; set; }
    [BindProperty] public string Barangay { get; set; }
    [BindProperty] public string City { get; set; }
    [BindProperty] public string Province { get; set; }
    [BindProperty] public string ZipCode { get; set; }
    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        //PERSONAL INFORMATION
        //   - Program Enrollment Information
        Course = Request.Form["inputCourse"];
        YearLevel = Request.Form["inputYearLevel"];
        // EnrollmentClassification = Request.Form["input"];
        SchoolYear = Request.Form["inputSchoolYear"];
        Term = Request.Form["inputTerm"];

        //   - Student's Information
        FirstName = Request.Form["inputFirstName"];
        MiddleName = Request.Form["inputMiddleName"];
        LastName = Request.Form["inputLastName"];
        Gender = Request.Form["inputGender"];
        Status = Request.Form["inputStatus"];
        Citizenship = Request.Form["inputCitizenship"];
        Birthday = Request.Form["inputBirthday"];
        Birthplace = Request.Form["inputBirthplace"];
        Religion = Request.Form["inputReligion"];

        //   - Address
        Street = Request.Form["inputStreet"];
        Barangay = Request.Form["inputBarangay"];
        City = Request.Form["inputCity"];
        Province = Request.Form["inputProvince"];
        ZipCode = Request.Form["inputZipCode"];
        
        UserTypeID = UserType.New;

        string query = "INSERT INTO `USER` (FirstName, LastName,  Birthday, UserTypeID) " +
                       "VALUES (@FirstName, @LastName, @Birthday, @UserTypeID)";

        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@FirstName", FirstName);
                cmd.Parameters.AddWithValue("@LastName", LastName);
                cmd.Parameters.AddWithValue("@Birthday", Birthday);
                cmd.Parameters.AddWithValue("@UserTypeID", UserTypeID);
                try
                {
                    con.Open();
                    int affectedRows = cmd.ExecuteNonQuery();
                    if (affectedRows > 0)
                    {
                        Console.WriteLine("Enrollee inserted successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Enrollee insertion failed.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
        
        /* i-change lang ni kung ready na ang next page */
        return RedirectToPage("Success");
    }
}