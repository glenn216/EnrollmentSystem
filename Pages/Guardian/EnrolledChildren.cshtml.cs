using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace EnrollmentSystem.Pages;

public class EnrolledChildrenModel : PageModel
{
    public List<EnrolledStudentsModel> FirstGradersList = new List<EnrolledStudentsModel>();
    public List<EnrolledStudentsModel> SecondGradersList = new List<EnrolledStudentsModel>();
    public List<EnrolledStudentsModel> ThirdGradersList = new List<EnrolledStudentsModel>();
    public List<EnrolledStudentsModel> FourthGradersList = new List<EnrolledStudentsModel>();
    public List<EnrolledStudentsModel> FifthGradersList = new List<EnrolledStudentsModel>();
    public List<EnrolledStudentsModel> SixthGradersList = new List<EnrolledStudentsModel>();
    
    public List<EnrolledChildrenModel> Children = new List<EnrolledChildrenModel>();
    
    public int GuardianID { get; set; }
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

    private _Student Student;
    private _Registration registration;

    public string RegistrationDate { get; set; }
    public void OnGet()
    {
        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            // list unverified registrations
            string query = "SELECT STUDENT.StudentID, STUDENT.GuardianID, FirstName, MiddleName, LastName, USERTYPE.Type, REGISTRATION.Year, REGISTRATION.isVerified, REGISTRATION.RegistrationDate, LEVEL.Level, CLASSIFICATION.Classification " +
                           "FROM STUDENT " +
                           "INNER JOIN REGISTRATION ON STUDENT.StudentID = REGISTRATION.StudentID " +
                           "INNER JOIN LEVEL ON LEVEL.LevelID = REGISTRATION.LevelID " +
                           "INNER JOIN CLASSIFICATION ON REGISTRATION.ClassificationID = CLASSIFICATION.ClassificationID " +
                           "INNER JOIN USERTYPE ON STUDENT.UserTypeID = USERTYPE.UserTypeID " +
                           "WHERE STUDENT.GuardianID = @GuardianID AND REGISTRATION.isVerified = 'true' " +
                           "ORDER BY RegistrationDate, LastName ASC";
            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    cmd.Parameters.AddWithValue("@GuardianID", TempData["GuardianID"].ToString());
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                EnrolledChildrenModel applicantItem = new EnrolledChildrenModel
                                {
                                    GuardianID = reader.GetInt32("GuardianID"),
                                    StudentID = reader.GetInt32("StudentID"),
                                    FirstName = reader.GetString("FirstName"),
                                    MiddleName = reader.GetString("MiddleName"),
                                    LastName = reader.GetString("LastName"),
                                    Level = reader.GetString("Level"),
                                    userType = reader.GetString("Type"),
                                    Classification = reader.GetString("Classification"),
                                    RegistrationDate = ((DateTime)reader["RegistrationDate"]).ToString("yyyy-MM-dd"),
                                    Year = reader.GetString("Year")
                                };
                                Children.Add(applicantItem);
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
        return RedirectToPage("ViewPersonalInformation");
    }
}