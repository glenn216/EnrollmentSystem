using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace EnrollmentSystem.Pages;

public class PersonalInformationModel : PageModel
{
    public List<PersonalInformationModel> personalInformation = new List<PersonalInformationModel>();

    // Program, Term, and Academic Year
    [BindProperty] public int ProgramID { get; set; }
    [BindProperty] public int LevelID { get; set; }
    // [BindProperty] public string EnrollmentClassification { get; set; }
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
    [BindProperty] public int BranchID { get; set; }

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
        
        BranchID = (int)TempData["BranchID"];

        UserTypeID = UserType.Student.New;

        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            con.Open();
            long userID = GetUserID(con);
            // check if the user's personal information does not yet exist
            if (userID == 0)
            {
                InsertUser(con);
                // update the UserID with the newly inserted record
                userID = GetUserID(con);
                InsertAddress(con, userID);
            }
            // check if there is no existing record
            if (isRegistrationExisting(con, userID) == false)
            {
                // insert the registration
                InsertRegistration(con, userID);
            }
            else
            {
                // if insertion of the registration failed
                Console.WriteLine("Enrollment failed.");
            }
            
        }

        /* i-change lang ni kung ready na ang next page */
        return RedirectToPage("Success");
    }
    

    private long GetUserID(MySqlConnection con)
    {
        // retrieve UserID
        const string query =
            "SELECT UserID FROM `USER` WHERE FirstName=@FirstName AND MiddleName=@MiddleName AND LastName=@LastName AND Gender=@Gender AND Status=@Status AND Citizenship=@Citizenship AND Birthday=@Birthday AND Birthplace=@Birthplace AND Religion=@Religion AND Phone=@Phone AND Email=@Email;";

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
            /*cmd.Parameters.AddWithValue("@Street", Street);
            cmd.Parameters.AddWithValue("@Barangay", Barangay);
            cmd.Parameters.AddWithValue("@City", City);
            cmd.Parameters.AddWithValue("@Province", Province);
            cmd.Parameters.AddWithValue("@ZipCode", ZipCode);*/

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
                            personalInformation.Add(userItem);
                        }
                        return personalInformation[0].UserID;
                    }
                    else
                    {
                        Console.WriteLine("The user's personal information does not exist.");
                        return 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return 0;
        }
    }

    private void InsertUser(MySqlConnection con)
    {
        // Personal information insertion
        string query =
            "INSERT INTO `USER` (UserTypeID, FirstName, MiddleName, LastName, Gender, Status, Citizenship, Birthday, Birthplace, Religion, Phone, Email) " +
            "VALUES (@UserTypeID, @FirstName, @MiddleName, @LastName, @Gender, @Status, @Citizenship, @Birthday, @Birthplace, @Religion, @Phone, @Email);";
        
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
    }
    private void InsertAddress(MySqlConnection con, long userID)
    {
        // Personal information insertion
        string query =
            "INSERT INTO `ADDRESS` (UserID, Street, Barangay, City, Province, ZipCode) " +
            "VALUES (@UserID, @Street, @Barangay, @City, @Province, @ZipCode);";
        
        using (MySqlCommand cmd = new MySqlCommand(query, con))
        {
            cmd.Parameters.AddWithValue("@UserID", userID);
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
                    Console.WriteLine("Address inserted successfully.");
                }
                else
                {
                    Console.WriteLine("Address insertion failed.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    private bool isRegistrationExisting(MySqlConnection con, long userID)
    {
        // check if there is an existing registration record with the same values
        const string query = "SELECT COUNT(*) FROM `REGISTRATION` WHERE UserID = @UserID AND RegistrationDate = @RegistrationDate AND LevelID = @LevelID AND ProgramID = @ProgramID AND TermID = @TermID AND Year = @Year";

        using (MySqlCommand cmd = new MySqlCommand(query, con))
        {
            cmd.Parameters.AddWithValue("@UserID", userID);
            cmd.Parameters.AddWithValue("@RegistrationDate", RegistrationDate);
            cmd.Parameters.AddWithValue("@LevelID", LevelID);
            cmd.Parameters.AddWithValue("@ProgramID", ProgramID);
            cmd.Parameters.AddWithValue("@TermID", TermID);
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
    private void InsertRegistration(MySqlConnection con, long userID)
    {
        // course information insertion
        string query = "INSERT INTO `REGISTRATION` (UserID, RegistrationDate, LevelID,  ProgramID, TermID, Year, BranchID) " +
                       "VALUES (@UserID, @RegistrationDate, @LevelID, @ProgramID, @TermID, @Year, @BranchID)";

        using (MySqlCommand cmd = new MySqlCommand(query, con))
        {
            // Student Information
            cmd.Parameters.AddWithValue("@UserID", userID);
            cmd.Parameters.AddWithValue("@RegistrationDate", RegistrationDate);
            cmd.Parameters.AddWithValue("@LevelID", LevelID);
            cmd.Parameters.AddWithValue("@ProgramID", ProgramID);
            cmd.Parameters.AddWithValue("@TermID", TermID);
            cmd.Parameters.AddWithValue("@Year", SchoolYear);
            cmd.Parameters.AddWithValue("@BranchID", BranchID);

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