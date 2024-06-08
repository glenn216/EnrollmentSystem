using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace EnrollmentSystem.Pages;

public class PersonalInformationModel : PageModel
{
    public List<PersonalInformationModel> User = new List<PersonalInformationModel>();

    // Program, Term, and Academic Year
    [BindProperty] public int ProgramID { get; set; }
    [BindProperty] public int LevelID { get; set; }
    [BindProperty] public string EnrollmentClassification { get; set; }
    [BindProperty] public string SchoolYear { get; set; }
    [BindProperty] public int TermID { get; set; }
    [BindProperty] public int UserTypeID { get; set; }
    
    [BindProperty, DisplayFormat(DataFormatString = "{0:MM-dd-yyyy}", ApplyFormatInEditMode = true)]
    public string RegistrationDate { get; set; }

    // Student's Information
    [BindProperty] public long UserID { get; set; }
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

    // Contact Information
    [BindProperty] public long Phone { get; set; }
    [BindProperty] public string Email { get; set; }

    // Address

    [BindProperty] public string Street { get; set; }
    [BindProperty] public string Barangay { get; set; }
    [BindProperty] public string City { get; set; }
    [BindProperty] public string Province { get; set; }
    [BindProperty] public int ZipCode { get; set; }

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        /*PERSONAL INFORMATION*/

        // Program Enrollment Information
        ProgramID = Convert.ToInt32(Request.Form["inputProgram"]);
        LevelID = Convert.ToInt32(Request.Form["inputYearLevel"]);
        // EnrollmentClassification = Request.Form["input"];
        SchoolYear = Request.Form["inputSchoolYear"];
        TermID = Convert.ToInt32(Request.Form["inputTerm"]);
        RegistrationDate = DateTime.Now.ToString("yyyy-MM-dd");

        // Student's Information
        FirstName = Request.Form["inputFirstName"];
        MiddleName = Request.Form["inputMiddleName"];
        LastName = Request.Form["inputLastName"];
        Gender = Request.Form["inputGender"];
        Status = Request.Form["inputStatus"];
        Citizenship = Request.Form["inputCitizenship"];
        Birthday = Request.Form["inputBirthday"];
        Birthplace = Request.Form["inputBirthplace"];
        Religion = Request.Form["inputReligion"];

        //Contact Information
        Phone = Convert.ToInt64(Request.Form["inputPhone"]);
        Email = Request.Form["inputEmail"];

        //   - Address
        Street = Request.Form["inputStreet"];
        Barangay = Request.Form["inputBarangay"];
        City = Request.Form["inputCity"];
        Province = Request.Form["inputProvince"];
        ZipCode = Convert.ToInt32(Request.Form["inputZipCode"]);

        UserTypeID = UserType.New;

        string query =
            "INSERT INTO `USER` (UserTypeID, FirstName, MiddleName, LastName,  Gender, Status, Citizenship, Birthday, Birthplace, Religion, Phone, Email, Street, Barangay, City, Province, ZipCode) " +
            "VALUES (@UserTypeID, @FirstName, @MiddleName, @LastName, @Gender, @Status, @Citizenship, @Birthday, @Birthplace, @Religion, @Phone, @Email, @Street, @Barangay, @City, @Province, @ZipCode)";

        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            con.Open();
            // Personal information submission
            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                // Student Information
                cmd.Parameters.AddWithValue("@UserTypeID", UserTypeID);
                cmd.Parameters.AddWithValue("@FirstName", FirstName);
                cmd.Parameters.AddWithValue("@MiddleName", MiddleName);
                cmd.Parameters.AddWithValue("@LastName", LastName);
                cmd.Parameters.AddWithValue("@Gender", Gender);
                cmd.Parameters.AddWithValue("@Status", Status);
                cmd.Parameters.AddWithValue("@Citizenship", Citizenship);
                cmd.Parameters.AddWithValue("@Birthday", Birthday);
                cmd.Parameters.AddWithValue("@Birthplace", Birthplace);
                cmd.Parameters.AddWithValue("@Religion", Religion);
                // Contact Information
                cmd.Parameters.AddWithValue("@Phone", Phone);
                cmd.Parameters.AddWithValue("@Email", Email);
                // Address
                cmd.Parameters.AddWithValue("@Street", Street);
                cmd.Parameters.AddWithValue("@Barangay", Barangay);
                cmd.Parameters.AddWithValue("@City", City);
                cmd.Parameters.AddWithValue("@Province", Province);
                cmd.Parameters.AddWithValue("@ZipCode", ZipCode);
                try
                {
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
            
            // retrieve UserID
            query = "SELECT UserID FROM `USER` WHERE FirstName=@FirstName AND MiddleName=@MiddleName AND LastName=@LastName AND Gender=@Gender AND Status=@Status AND Citizenship=@Citizenship AND Birthday=@Birthday AND Birthplace=@Birthplace AND Religion=@Religion AND Phone=@Phone AND Email=@Email AND Street=@Street AND Barangay=@Barangay AND City=@City AND Province=@Province AND ZipCode=@ZipCode";

            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@FirstName", FirstName);
                cmd.Parameters.AddWithValue("@MiddleName", MiddleName);
                cmd.Parameters.AddWithValue("@LastName", LastName);
                cmd.Parameters.AddWithValue("@Gender", Gender);
                cmd.Parameters.AddWithValue("@Status", Status);
                cmd.Parameters.AddWithValue("@Citizenship", Citizenship);
                cmd.Parameters.AddWithValue("@Birthday", Birthday);
                cmd.Parameters.AddWithValue("@Birthplace", Birthplace);
                cmd.Parameters.AddWithValue("@Religion", Religion);
                cmd.Parameters.AddWithValue("@Phone", Phone);
                cmd.Parameters.AddWithValue("@Email", Email);
                cmd.Parameters.AddWithValue("@Street", Street);
                cmd.Parameters.AddWithValue("@Barangay", Barangay);
                cmd.Parameters.AddWithValue("@City", City);
                cmd.Parameters.AddWithValue("@Province", Province);
                cmd.Parameters.AddWithValue("@ZipCode", ZipCode);

                try
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                PersonalInformationModel userItem = new PersonalInformationModel()
                                {
                                    UserID = Convert.ToInt64(reader["UserID"].ToString()),
                                };
                                User.Add(userItem);
                            }
                        }
                        else
                        {
                            Console.WriteLine("No rows found.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            // submit course information
            query = "INSERT INTO `REGISTRATION` (UserID, RegistrationDate, LevelID,  ProgramID, TermID, Year) " +
                    "VALUES (@UserID, @RegistrationDate, @LevelID, @ProgramID, @TermID, @Year)";

            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                // Student Information
                cmd.Parameters.AddWithValue("@UserID", User[0].UserID);
                cmd.Parameters.AddWithValue("@RegistrationDate", RegistrationDate);
                cmd.Parameters.AddWithValue("@LevelID", LevelID);
                cmd.Parameters.AddWithValue("@ProgramID", ProgramID);
                cmd.Parameters.AddWithValue("@TermID", TermID);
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

        /* i-change lang ni kung ready na ang next page */
        return RedirectToPage("Success");
    }
}