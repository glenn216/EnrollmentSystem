using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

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

    public IActionResult OnPost()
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
            if (Guardian.GuardianID == -1)
            {
                Console.WriteLine("Inserting guardian information.");
                new Insert().Guardian(con, Guardian);
                Guardian.GuardianID = new Retrieve().GuardianID(con, Guardian);
                Console.WriteLine($"Current Guardian ID: {Guardian.GuardianID}");
            }

            // check if the address information does not yet exist
            if (addressID == -1)
            {
                Console.WriteLine("Inserting address information.");
                new Insert().Address(con, Address);
                addressID = new Retrieve().AddressID(con, Address);
                Console.WriteLine($"Current Address ID: {addressID}");
            }

            // check if the user's personal information does not yet exist
            if (Student.StudentID == -1)
            {
                Console.WriteLine("Inserting student information.");
                new Insert().Student(con, addressID, Guardian.GuardianID, Student);
                Student.StudentID = new Retrieve().StudentID(con, Student);
                Console.WriteLine($"Current Student ID: {Student.StudentID}");
            }

            // check if there is no existing record
            if (Student.StudentID != -1)
            {
                if (isRegistrationExisting(con, Student.StudentID) == false)
                {
                    // insert the registration
                    InsertRegistration(con, Student.StudentID);
                }
            }
            else
            {
                // if insertion of the registration failed
                Console.WriteLine("Enrollment failed.");
                return null;
            }
           
        }

        /* i-change lang ni kung ready na ang next page */
        return RedirectToPage("Success");
    }

    private bool isRegistrationExisting(MySqlConnection con, long studentID)
    {
        // check if there is an existing registration record with the same values
        const string query =
            "SELECT COUNT(*) FROM `REGISTRATION` WHERE StudentID = @StudentID AND RegistrationDate = @RegistrationDate AND Year = @Year";

        using (MySqlCommand cmd = new MySqlCommand(query, con))
        {
            cmd.Parameters.AddWithValue("@StudentID", studentID);
            cmd.Parameters.AddWithValue("@RegistrationDate", RegistrationDate);
            cmd.Parameters.AddWithValue("@LevelID", LevelID);
            cmd.Parameters.AddWithValue("@Year", SchoolYear);

            int count = Convert.ToInt32(cmd.ExecuteScalar());

            if (count > 0)
            {
                Console.WriteLine("Registration already exists.");
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    private void InsertRegistration(MySqlConnection con, long studentID)
    {
        // course information insertion
        string query = "INSERT INTO `REGISTRATION` (StudentID, ClassificationID, RegistrationDate, LevelID, Year) " +
                       "VALUES (@StudentID, @ClassificationID, @RegistrationDate, @LevelID, @Year)";

        using (MySqlCommand cmd = new MySqlCommand(query, con))
        {
            // Student Information
            cmd.Parameters.AddWithValue("@StudentID", studentID);
            cmd.Parameters.AddWithValue("@ClassificationID", _Student.Classification.New);
            cmd.Parameters.AddWithValue("@RegistrationDate", RegistrationDate);
            cmd.Parameters.AddWithValue("@LevelID", LevelID);
            cmd.Parameters.AddWithValue("@Year", SchoolYear);

            try
            {
                int affectedRows = cmd.ExecuteNonQuery();
                if (affectedRows > 0)
                {
                    Console.WriteLine("Registration inserted successfully.");
                }
                else
                {
                    Console.WriteLine("Registration insertion failed.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}