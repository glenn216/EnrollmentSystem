using System.ComponentModel.DataAnnotations;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace EnrollmentSystem.Pages;

public class ApplicantsModel : PageModel
{
    public List<ApplicantsModel> FirstGradersList = new List<ApplicantsModel>();
    public List<ApplicantsModel> SecondGradersList = new List<ApplicantsModel>();
    public List<ApplicantsModel> ThirdGradersList = new List<ApplicantsModel>();
    public List<ApplicantsModel> FourthGradersList = new List<ApplicantsModel>();
    public List<ApplicantsModel> FifthGradersList = new List<ApplicantsModel>();
    public List<ApplicantsModel> SixthGradersList = new List<ApplicantsModel>();
    
    public int StudentID { get; set; }
    public string FirstName { get; set; }
    public string MiddleName { get; set; }
    public string LastName { get; set; }
    public bool isVerified { get; set; }
    public string verificationStatus { get; set; }
    public string userType { get; set; }
    public string Level { get; set; }
    public string Year { get; set; }
    public string Classification { get; set; }
    [BindProperty, DisplayFormat(DataFormatString = "{0:MM-dd-yyyy}", ApplyFormatInEditMode = true)]
    public string RegistrationDate { get; set; }
    public bool isApplicantsEmpty { get; set; }

    private _Student Student;
    private _Registration registration;
    public void OnGet()
    {
        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            // list unverified registrations
            string query = "SELECT STUDENT.StudentID, FirstName, MiddleName, LastName, USERTYPE.Type, REGISTRATION.Year, REGISTRATION.isVerified, LEVEL.Level, REGISTRATION.RegistrationDate, CLASSIFICATION.Classification " +
                           "FROM STUDENT " +
                           "INNER JOIN REGISTRATION ON STUDENT.StudentID = REGISTRATION.StudentID " +
                           "INNER JOIN LEVEL ON LEVEL.LevelID = REGISTRATION.LevelID " +
                           "INNER JOIN CLASSIFICATION ON REGISTRATION.ClassificationID = CLASSIFICATION.ClassificationID " +
                           "INNER JOIN USERTYPE ON STUDENT.UserTypeID = USERTYPE.UserTypeID " +
                           "WHERE REGISTRATION.isVerified = 'false' ";
            for (int i = 1; i <= 6; i++)
            {
                string new_query = query + $"AND REGISTRATION.LevelID = {i} ORDER BY RegistrationDate, LastName ASC";
                using (MySqlCommand cmd = new MySqlCommand(new_query, con))
                {
                    try
                    {
                        if (con.State == ConnectionState.Closed)
                        {
                            Console.WriteLine("The connection is already open.");
                            con.Open();
                        }
                        ExecuteQuery(cmd, i);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
            }
        }
    }
    
    private void ExecuteQuery(MySqlCommand cmd, int gradeLevel)
    {
        using (MySqlDataReader reader = cmd.ExecuteReader())
        {
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    ApplicantsModel studentItem = new ApplicantsModel()
                    {
                        StudentID = reader.GetInt32("StudentID"),
                        FirstName = reader.GetString("FirstName"),
                        MiddleName = reader.GetString("MiddleName"),
                        LastName = reader.GetString("LastName"),
                        Level = reader.GetString("Level"),
                        userType = reader.GetString("Type"),
                        Classification = reader.GetString("Classification"),
                        RegistrationDate = ((DateTime)reader["RegistrationDate"]).ToString("yyyy-MM-dd"),
                        Year = reader.GetString("Year"),
                        isVerified = Convert.ToBoolean(reader["isVerified"].ToString())
                    };
                    switch (gradeLevel)
                    {
                        case 1:
                            FirstGradersList.Add(studentItem);
                            break;
                        case 2:
                            SecondGradersList.Add(studentItem);
                            break;
                        case 3:
                            ThirdGradersList.Add(studentItem);
                            break;
                        case 4:
                            FourthGradersList.Add(studentItem);
                            break;
                        case 5:
                            FifthGradersList.Add(studentItem);
                            break;
                        case 6:
                            SixthGradersList.Add(studentItem);
                            break;
                    }
                }
            }
            else
            {
                isApplicantsEmpty = true;
                Console.WriteLine("No rows found.");
            }
        }
    }
    public async Task<IActionResult> OnPostViewAsync()
    {
        TempData["StudentID"] = Request.Form["studentID"].ToString();
        TempData["YearLevel"] = Request.Form["yearLevel"].ToString();
        TempData["SchoolYear"] = Request.Form["schoolYear"].ToString();
        TempData.Keep();
        return RedirectToPage("ViewPersonalInformation");
    }
    public IActionResult OnPostLogout()
    {
        TempData["AuthenticationStatus"] = "false";
        TempData.Remove("Name");
        TempData.Keep();
        return RedirectToPage("Login");
    }
    public async Task<IActionResult> OnPostVerifyAsync()

    {
        // Edit account logic here
        Student.StudentID = Convert.ToInt64(Request.Form["studentID"].ToString());
        registration.YearLevel = Request.Form["yearLevel"].ToString();
        registration.SchoolYear = Request.Form["schoolYear"].ToString();
        int registrationID = GetRegistrationID(Student.StudentID, registration.YearLevel, registration.SchoolYear);

        string query = @"UPDATE REGISTRATION " +
                       "SET isVerified = 'true' " +
                       "WHERE RegistrationID = @RegistrationID;";
        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@RegistrationID", registrationID);
                try
                {
                    con.Open();
                    int affectedRows = cmd.ExecuteNonQuery();
                    if (affectedRows > 0)
                    {
                        Console.WriteLine("Applicant had been verified successfully.");
                        CreateAccount(con, Student.StudentID);
                    }
                    else
                    {
                        Console.WriteLine("Applicant verification failed.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
        return RedirectToPage("./Applicants");
    }

    public void CreateAccount(MySqlConnection con, long StudentID)
    {
        int guardianID = new Retrieve().GuardianID(con, StudentID);
        int count = new Count().GuardianAccountID(con, guardianID);
        Console.WriteLine("The count is " + count);
        if (count <= 0)
        {
            string query = "INSERT INTO `ACCOUNT` (GuardianID, Username, Password) " +
                           "VALUES (@GuardianID, @Username, @Password)";
            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                string password = new HashAlgorithm().GetMD5Hash("Password@123");
                cmd.Parameters.AddWithValue("@GuardianID", guardianID);
                cmd.Parameters.AddWithValue("@Username", GenerateUsername(con, StudentID, guardianID));
                cmd.Parameters.AddWithValue("@Password", password);
                try
                {
                    int affectedRows = cmd.ExecuteNonQuery();
                    if (affectedRows > 0)
                    {
                        Console.WriteLine("Account inserted successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Account inserted failed.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
    }

    public string GenerateUsername(MySqlConnection con, long StudentID, int GuardianID)
    {
        string query =
            "SELECT `GUARDIAN`.LastName " +
            "FROM `GUARDIAN` " +
            "WHERE `GUARDIAN`.GuardianID = @GuardianID;";
        
        using (MySqlCommand cmd = new MySqlCommand(query, con))
        {
            cmd.Parameters.AddWithValue("@GuardianID", GuardianID);

            object result = cmd.ExecuteScalar();

            if (result != null)
            {
                string lastName = Convert.ToString(result).ToLower();
                string username = $"{lastName}{GuardianID}";
                Console.WriteLine($"The creation of username is successful {username}");
                return username;
                //return Convert.ToInt32(result);
            }
            else
            {
                Console.WriteLine("The creation of username failed.");
                return null;
            }
        }
    }
    public int GetRegistrationID(long studentID, string yearLevel, string schoolYear)
    {
        const string query =
            "SELECT REGISTRATION.RegistrationID FROM REGISTRATION INNER JOIN LEVEL ON REGISTRATION.LevelID = LEVEL.LevelID WHERE StudentID = @StudentID AND LEVEL.Level = @Level AND REGISTRATION.Year = @Year;";

        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            con.Open();

            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@StudentID", studentID);
                cmd.Parameters.AddWithValue("@Level", yearLevel);
                cmd.Parameters.AddWithValue("@Year", schoolYear);

                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    Console.WriteLine($"Registration ID {result} is found.");
                    return Convert.ToInt32(result);
                }
                else
                {
                    Console.WriteLine("Registration ID not found.");
                    return 0;
                }
            }
        }
    }
    public async Task<IActionResult> OnPostRejectAsync()
    {
        string query = "DELETE FROM REGISTRATION WHERE RegistrationID = @RegistrationID;";
        Student.StudentID = Convert.ToInt64(Request.Form["studentID"].ToString());
        registration.YearLevel = Request.Form["yearLevel"].ToString();
        registration.SchoolYear = Request.Form["schoolYear"].ToString();
        int registrationID = GetRegistrationID(Student.StudentID, registration.YearLevel, registration.SchoolYear);
        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@RegistrationID", registrationID);
                try
                {
                    con.Open();
                    int affectedRows = cmd.ExecuteNonQuery();
                    if (affectedRows > 0)
                    {
                        Console.WriteLine("Registration deleted successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Registration not found or deletion failed.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
        return RedirectToPage("./Applicants");
    }
}