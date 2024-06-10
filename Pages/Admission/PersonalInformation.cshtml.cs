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
    [BindProperty] public int UserTypeID { get; set; }

    [BindProperty, DisplayFormat(DataFormatString = "{0:MM-dd-yyyy}", ApplyFormatInEditMode = true)]
    public string GuardianBirthday { get; set; }

    [BindProperty, DisplayFormat(DataFormatString = "{0:MM-dd-yyyy}", ApplyFormatInEditMode = true)]
    public string Birthday { get; set; }

    public string RegistrationDate { get; set; }

    Student Student = new Student();
    Address Address = new Address();
    Guardian Guardian = new Guardian();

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

        //Contact Information
        Student.Phone = Convert.ToInt64(Request.Form["inputPhone"]);
        Student.Email = Request.Form["inputEmail"];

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
            Student.StudentID = GetStudentID(con);
            Console.WriteLine($"Student ID: {Student.StudentID}");

            Guardian.GuardianID = GetGuardianID(con);
            Console.WriteLine($"Guardian ID: {Guardian.GuardianID}");

            int addressID = GetAddressID(con);
            Console.WriteLine($"Address ID: {addressID}");

            // check if the guardian's personal information does not yet exist
            if (Guardian.GuardianID == -1)
            {
                Console.WriteLine("Inserting guardian information.");
                InsertGuardian(con);
                Guardian.GuardianID = GetGuardianID(con);
                Console.WriteLine($"Current Guardian ID: {Guardian.GuardianID}");
            }

            // check if the address information does not yet exist
            if (addressID == -1)
            {
                Console.WriteLine("Inserting address information.");
                InsertAddress(con);
                addressID = GetAddressID(con);
                Console.WriteLine($"Current Address ID: {addressID}");
            }

            // check if the user's personal information does not yet exist
            if (Student.StudentID == -1)
            {
                Console.WriteLine("Inserting student information.");
                InsertStudent(con, addressID, Guardian.GuardianID);
                Student.StudentID = GetStudentID(con);
                Console.WriteLine($"Current Student ID: {Student.StudentID}");
            }

            // check if there is no existing record
            if (isRegistrationExisting(con, Student.StudentID) == false)
            {
                // insert the registration
                InsertRegistration(con, Student.StudentID);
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


    private long GetStudentID(MySqlConnection con)
    {
        // retrieve StudentID
        const string query =
            "SELECT StudentID FROM `STUDENT` WHERE FirstName=@FirstName AND MiddleName=@MiddleName AND LastName=@LastName AND Gender=@Gender AND Status=@Status AND Citizenship=@Citizenship AND Birthday=@Birthday AND Birthplace=@Birthplace AND Religion=@Religion AND Phone=@Phone AND Email=@Email;";

        using (MySqlCommand cmd = new MySqlCommand(query, con))
        {
            cmd.Parameters.AddWithValue("@FirstName", Student.FirstName);
            cmd.Parameters.AddWithValue("@MiddleName", Student.MiddleName);
            cmd.Parameters.AddWithValue("@LastName", Student.LastName);
            cmd.Parameters.AddWithValue("@Gender", Student.Gender);
            cmd.Parameters.AddWithValue("@Status", Student.Status);
            cmd.Parameters.AddWithValue("@Citizenship", Student.Citizenship);
            cmd.Parameters.AddWithValue("@Birthday", Student.Birthday);
            cmd.Parameters.AddWithValue("@Birthplace", Student.Birthplace);
            cmd.Parameters.AddWithValue("@Religion", Student.Religion);
            cmd.Parameters.AddWithValue("@Phone", Student.Phone);
            cmd.Parameters.AddWithValue("@Email", Student.Email);

            try
            {
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    return Convert.ToInt64(result);
                }
                else
                {
                    Console.WriteLine("The student's information does not exist.");
                    return -1;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }

    private int GetGuardianID(MySqlConnection con)
    {
        // retrieve UserID
        const string query =
            "SELECT GuardianID FROM `GUARDIAN` WHERE FirstName=@GuardianFirstName AND MiddleName=@GuardianMiddleName AND LastName=@GuardianLastName AND Relationship=@GuardianRelationship AND Birthday=@GuardianBirthday AND Religion=@GuardianReligion AND Phone=@GuardianPhone AND Email=@GuardianEmail;";

        using (MySqlCommand cmd = new MySqlCommand(query, con))
        {
            cmd.Parameters.AddWithValue("@GuardianFirstName", Guardian.FirstName);
            cmd.Parameters.AddWithValue("@GuardianMiddleName", Guardian.MiddleName);
            cmd.Parameters.AddWithValue("@GuardianLastName", Guardian.LastName);
            cmd.Parameters.AddWithValue("@GuardianRelationship", Guardian.Relationship);
            cmd.Parameters.AddWithValue("@GuardianBirthday", Guardian.Birthday);
            cmd.Parameters.AddWithValue("@GuardianReligion", Guardian.Religion);
            cmd.Parameters.AddWithValue("@GuardianPhone", Guardian.Phone);
            cmd.Parameters.AddWithValue("@GuardianEmail", Guardian.Email);

            try
            {
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    return Convert.ToInt32(result);
                }
                else
                {
                    Console.WriteLine("The guardian's personal information does not exist.");
                    return -1;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }

    //TO-DO
    private long InsertStudent(MySqlConnection con, int addressID, int guardianID)
    {
        // Personal information insertion
        string query =
            "INSERT INTO `STUDENT` (AddressID, GuardianID, FirstName, MiddleName, LastName, Gender, Status, Citizenship, Birthday, Birthplace, Religion, Phone, Email) " +
            "VALUES (@AddressID, @GuardianID, @FirstName, @MiddleName, @LastName, @Gender, @Status, @Citizenship, @Birthday, @Birthplace, @Religion, @Phone, @Email);";

        using (MySqlCommand cmd = new MySqlCommand(query, con))
        {
            // Student Information
            cmd.Parameters.AddWithValue("@AddressID", addressID);
            cmd.Parameters.AddWithValue("@GuardianID", guardianID);
            cmd.Parameters.AddWithValue("@FirstName", Student.FirstName);
            cmd.Parameters.AddWithValue("@MiddleName", Student.MiddleName);
            cmd.Parameters.AddWithValue("@LastName", Student.LastName);
            cmd.Parameters.AddWithValue("@Gender", Student.Gender);
            cmd.Parameters.AddWithValue("@Status", Student.Status);
            cmd.Parameters.AddWithValue("@Citizenship", Student.Citizenship);
            cmd.Parameters.AddWithValue("@Birthday", Student.Birthday);
            cmd.Parameters.AddWithValue("@Birthplace", Student.Birthplace);
            cmd.Parameters.AddWithValue("@Religion", Student.Religion);
            // Contact Information
            cmd.Parameters.AddWithValue("@Phone", Student.Phone);
            cmd.Parameters.AddWithValue("@Email", Student.Email);

            try
            {
                int affectedRows = cmd.ExecuteNonQuery();
                if (affectedRows > 0)
                {
                    Console.WriteLine("Student inserted successfully.");
                    return GetStudentID(con);
                }
                else
                {
                    Console.WriteLine("Student insertion failed.");
                    return 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }

    private void InsertGuardian(MySqlConnection con)
    {
        // Personal information insertion
        UserTypeID = UserType.Guardian;
        string query =
            "INSERT INTO `GUARDIAN` (UserTypeID, FirstName, MiddleName, LastName, Relationship, Birthday, Religion, Phone, Email) " +
            "VALUES (@UserTypeID, @FirstName, @MiddleName, @LastName, @Relationship, @Birthday, @Religion, @Phone, @Email);";

        using (MySqlCommand cmd = new MySqlCommand(query, con))
        {
            // Student Information
            cmd.Parameters.AddWithValue("@UserTypeID", UserTypeID);
            cmd.Parameters.AddWithValue("@FirstName", Guardian.FirstName);
            cmd.Parameters.AddWithValue("@MiddleName", Guardian.MiddleName);
            cmd.Parameters.AddWithValue("@LastName", Guardian.LastName);
            cmd.Parameters.AddWithValue("@Relationship", Guardian.Relationship);
            cmd.Parameters.AddWithValue("@Birthday", Guardian.Birthday);
            cmd.Parameters.AddWithValue("@Religion", Guardian.Religion);
            // Contact Information
            cmd.Parameters.AddWithValue("@Phone", Guardian.Phone);
            cmd.Parameters.AddWithValue("@Email", Guardian.Email);
            try
            {
                int affectedRows = cmd.ExecuteNonQuery();
                if (affectedRows > 0)
                {
                    Console.WriteLine("Guardian inserted successfully.");
                }
                else
                {
                    Console.WriteLine("Guadrian insertion failed.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Guadrian insertion failed.");
                Console.WriteLine(ex.Message);
            }
        }
    }

    private int GetAddressID(MySqlConnection con)
    {
        // retrieve AddressID
        const string query =
            "SELECT AddressID FROM `ADDRESS` WHERE Street=@Street AND Barangay=@Barangay AND City=@City AND Province=@Province AND ZipCode=@ZipCode;";

        using (MySqlCommand cmd = new MySqlCommand(query, con))
        {
            cmd.Parameters.AddWithValue("@Street", Address.Street);
            cmd.Parameters.AddWithValue("@Barangay", Address.Barangay);
            cmd.Parameters.AddWithValue("@City", Address.City);
            cmd.Parameters.AddWithValue("@Province", Address.Province);
            cmd.Parameters.AddWithValue("@ZipCode", Address.ZipCode);
            try
            {
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    return Convert.ToInt32(result);
                }
                else
                {
                    Console.WriteLine("The user's address information does not exist.");
                    return -1;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }

    private void InsertAddress(MySqlConnection con)
    {
        // Personal information insertion
        string query =
            "INSERT INTO `ADDRESS` (Street, Barangay, City, Province, ZipCode) " +
            "VALUES (@Street, @Barangay, @City, @Province, @ZipCode);";

        using (MySqlCommand cmd = new MySqlCommand(query, con))
        {
            // Address
            cmd.Parameters.AddWithValue("@AddressID", Address.AddressID);
            cmd.Parameters.AddWithValue("@Street", Address.Street);
            cmd.Parameters.AddWithValue("@Barangay", Address.Barangay);
            cmd.Parameters.AddWithValue("@City", Address.City);
            cmd.Parameters.AddWithValue("@Province", Address.Province);
            cmd.Parameters.AddWithValue("@ZipCode", Address.ZipCode);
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

    private bool isRegistrationExisting(MySqlConnection con, long studentID)
    {
        // check if there is an existing registration record with the same values
        const string query =
            "SELECT COUNT(*) FROM `REGISTRATION` WHERE StudentID = @StudentID AND RegistrationDate = @RegistrationDate AND LevelID = @LevelID AND Year = @Year";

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
        string query = "INSERT INTO `REGISTRATION` (StudentID, RegistrationDate, LevelID, Year) " +
                       "VALUES (@StudentID, @RegistrationDate, @LevelID, @Year)";

        using (MySqlCommand cmd = new MySqlCommand(query, con))
        {
            // Student Information
            cmd.Parameters.AddWithValue("@StudentID", studentID);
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