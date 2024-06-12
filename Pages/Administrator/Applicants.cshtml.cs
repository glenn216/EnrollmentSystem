using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace EnrollmentSystem.Pages;

public class ApplicantsModel : PageModel
{
    public List<ApplicantsModel> Applicants = new List<ApplicantsModel>();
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
    public bool isApplicantsEmpty { get; set; }
    [BindProperty] public int SelectedAccountID { get; set; }

    private Student Student;
    private _Registration registration;
    public void OnGet()
    {
        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            // list unverified registrations
            string query = "SELECT `STUDENT`.StudentID, FirstName, MiddleName, LastName, USERTYPE.Type, REGISTRATION.isVerified, REGISTRATION.Year, LEVEL.Level, CLASSIFICATION.Classification " +
                           "FROM STUDENT " +
                           "INNER JOIN REGISTRATION ON STUDENT.StudentID = REGISTRATION.StudentID " +
                           "INNER JOIN LEVEL ON LEVEL.LevelID = REGISTRATION.LevelID " +
                           "INNER JOIN CLASSIFICATION ON REGISTRATION.ClassificationID = CLASSIFICATION.ClassificationID " +
                           "INNER JOIN USERTYPE ON STUDENT.UserTypeID = USERTYPE.UserTypeID " +
                           "WHERE REGISTRATION.isVerified = 'false';";

            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                ApplicantsModel applicantItem = new ApplicantsModel
                                {
                                    StudentID = reader.GetInt32("StudentID"),
                                    FirstName = reader.GetString("FirstName"),
                                    MiddleName = reader.GetString("MiddleName"),
                                    LastName = reader.GetString("LastName"),
                                    Level = reader.GetString("Level"),
                                    userType = reader.GetString("Type"),
                                    Classification = reader.GetString("Classification"),
                                    Year = reader.GetString("Year"),
                                    isVerified = Convert.ToBoolean(reader["isVerified"].ToString()),
                                    verificationStatus = isVerified ? "Verified" : "Unverified",
                                };
                                Applicants.Add(applicantItem);
                            }
                        }
                        else
                        {
                            isApplicantsEmpty = true;
                            Console.WriteLine("No rows found.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
    }
    public async Task<IActionResult> OnPostViewAsync()
    {
        TempData["StudentID"] = Request.Form["studentID"].ToString();
        TempData["YearLevel"] = Request.Form["yearLevel"].ToString();
        TempData["SchoolYear"] = Request.Form["schoolYear"].ToString();
        TempData.Keep();
        return RedirectToPage("ViewApplicantInformation");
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