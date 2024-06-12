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
    public async Task<IActionResult> OnPostViewAsync(int id)

    {
        // Edit account logic here
        TempData["StudentID"] = Request.Form["studentID"].ToString();
        TempData["YearLevel"] = Request.Form["yearLevel"].ToString();
        TempData["SchoolYear"] = Request.Form["schoolYear"].ToString();
        TempData.Keep();
        return RedirectToPage("ViewApplicantInformation");
    }
}