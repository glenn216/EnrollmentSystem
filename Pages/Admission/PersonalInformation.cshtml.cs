using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using IHostingEnvironment = Microsoft.Extensions.Hosting.IHostingEnvironment;

namespace EnrollmentSystem.Pages;

public class PersonalInformationModel : PageModel
{
   // Grade Level and School Year
    [BindProperty] public int LevelID { get; set; }
    [BindProperty] public string SchoolYear { get; set; }

    [BindProperty, DisplayFormat(DataFormatString = "{0:MM-dd-yyyy}", ApplyFormatInEditMode = true)]
    public string GuardianBirthday { get; set; }

    [BindProperty, DisplayFormat(DataFormatString = "{0:MM-dd-yyyy}", ApplyFormatInEditMode = true)]
    public string Birthday { get; set; }

    public string RegistrationDate { get; set; }

    _Student Student;
    _Address Address;
    _Guardian Guardian;

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPost()
    {
        /*PERSONAL INFORMATION*/

        // Grade Level and School Year
        LevelID = Convert.ToInt32(Request.Form["inputYearLevel"]);
        SchoolYear = Request.Form["inputSchoolYear"];
        RegistrationDate = DateTime.Now.ToString("yyyy-MM-dd");

        // Student's Information
        Student.FirstName = Request.Form["inputFirstName"];
        Student.MiddleName = Request.Form["inputMiddleName"];
        Student.LastName = Request.Form["inputLastName"];
        Student.Gender = Request.Form["inputGender"];
        Student.Status = Request.Form["inputStatus"];
        Student.Citizenship = Request.Form["inputCitizenship"];
        Student.Birthday = Request.Form["inputBirthday"];
        Student.Birthplace = Request.Form["inputBirthplace"];
        Student.Religion = Request.Form["inputReligion"];

        //   - Address
        Address.Street = Request.Form["inputStreet"];
        Address.Barangay = Request.Form["inputBarangay"];
        Address.City = Request.Form["inputCity"];
        Address.Province = Request.Form["inputProvince"];
        Address.ZipCode = Convert.ToInt32(Request.Form["inputZipCode"]);

        // Guardian's Information
        Guardian.FirstName = Request.Form["inputGuardianFirstName"];
        Guardian.MiddleName = Request.Form["inputGuardianMiddleName"];
        Guardian.LastName = Request.Form["inputGuardianLastName"];
        Guardian.Relationship = Request.Form["inputGuardianRelationship"];
        Guardian.Birthday = Request.Form["inputGuardianBirthday"];
        Guardian.Religion = Request.Form["inputGuardianReligion"];
        //Guardian's Contact Information
        Guardian.Phone = Convert.ToInt64(Request.Form["inputGuardianPhone"]);
        Guardian.Email = Request.Form["inputGuardianEmail"];
        
       // public IFormFile fileInputSchoolForm10 { get; set; }
        // VALIDATION
        //string fileInputSchoolForm10 = Request.Form["fileInputSchoolForm10"].ToString();
        //IFormFile fileInputSchoolForm10 = HttpContext.Request.Form.Files["fileInputSchoolForm10"];
        string fileInputBirthCertificate = Request.Form["fileInputBirthCertificate"].ToString();

        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            con.Open();
            Student.StudentID = new Retrieve().StudentID(con, Student);
            Console.WriteLine($"Student ID: {Student.StudentID}");

            Guardian.GuardianID = new Retrieve().GuardianID(con, Guardian);
            Console.WriteLine($"Guardian ID: {Guardian.GuardianID}");

            int addressID = new Retrieve().AddressID(con, Address);
            Console.WriteLine($"Address ID: {addressID}");

            // check if the guardian's personal information does not yet exist
            if (Guardian.GuardianID == 0)
            {
                Console.WriteLine("Inserting guardian information.");
                new Insert().Guardian(con, Guardian);
                Guardian.GuardianID = new Retrieve().GuardianID(con, Guardian);
                Console.WriteLine($"Current Guardian ID: {Guardian.GuardianID}");
            }

            // check if the address information does not yet exist
            if (addressID == 0)
            {
                Console.WriteLine("Inserting address information.");
                new Insert().Address(con, Address);
                addressID = new Retrieve().AddressID(con, Address);
                Console.WriteLine($"Current Address ID: {addressID}");
            }
            // check if there is existing record
            if (Student.StudentID > 0)
            {
                // if insertion of the registration failed
                Console.WriteLine("Enrollment failed.");
                TempData["ErrorMessage"] = "The student already has an existing record. Please proceed to enroll as an existing student.";
                TempData.Keep();
                return RedirectToPage("./PersonalInformation");
            }

            // check if the user's personal information does not yet exist
            if (Student.StudentID == 0 || Student.StudentID == -1)
            {
                Console.WriteLine("Inserting student information.");
                new Insert().Student(con, addressID, Guardian.GuardianID, Student);
                Student.StudentID = new Retrieve().StudentID(con, Student);
                Console.WriteLine($"Current Student ID: {Student.StudentID}");
            }

            // check if there is no existing record
            if (Student.StudentID != -1)
            {
                if (new Retrieve().isRegistrationExisting(con, Student.StudentID, RegistrationDate, LevelID, SchoolYear) == false)
                {
                    
                    // insert the registration
                    new Insert().Registration(con, Student.StudentID, RegistrationDate, LevelID, SchoolYear, _Student.Classification.New);
                }
                else
                {
                    Console.WriteLine("Enrollment failed.");
                    TempData["ErrorMessage"] = "The student already has an existing registration record.";
                    TempData.Keep();
                    //ModelState.AddModelError("ERROR", "Enrollment failed.");
                    return RedirectToPage("./PersonalInformation");
                }
            }
        }

        TempData["EnrolleeName"] = Student.FirstName;
        TempData["GuardianEmail"] = Guardian.Email;
        TempData.Keep();
        /* i-change lang ni kung ready na ang next page */
        return RedirectToPage("Success");
    }
}