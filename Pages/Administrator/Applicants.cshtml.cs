using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace EnrollmentSystem.Pages;

public class ApplicantsModel : PageModel
{
    public List<ApplicantsModel> Applicants = new List<ApplicantsModel>();
    public int UserID { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public bool isVerified { get; set; }
    public string verificationStatus { get; set; }
    public string userType { get; set; }
    [BindProperty] public int SelectedAccountID { get; set; }
    public void OnGet()
    {
        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            // list unverified registrations
            string query = @"SELECT `USER`.UserID, FirstName, LastName, Email, USERTYPE.Type, REGISTRATION.isVerified " +
                           "FROM USER " +
                           "INNER JOIN USERTYPE ON USER.UserTypeID = USERTYPE.UserTypeID " +
                           "INNER JOIN REGISTRATION ON USER.UserID = REGISTRATION.UserID " +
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
                                    UserID = Convert.ToInt32(reader["UserID"].ToString()),
                                    FirstName = reader["FirstName"].ToString(),
                                    LastName = reader["LastName"].ToString(),
                                    userType = reader["Type"].ToString(),
                                    Email = reader["Email"].ToString(),
                                    isVerified = Convert.ToBoolean(reader["isVerified"].ToString()),
                                    verificationStatus = isVerified ? "verified" : "unverified",
                                };
                                Applicants.Add(applicantItem);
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
        }
    }
}