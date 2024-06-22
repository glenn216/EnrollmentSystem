using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace EnrollmentSystem.Pages;

public class GuardianLoginModel : PageModel
{
    private int Role { get; set; }
    private int GuardianID { get; set; }
    private string Username { get; set; }
    private string Password { get; set; }

    public void OnGet()
    {
    }

    private string getFirstName(string username)
    {
        string firstName = null;

        string query =
            "SELECT `GUARDIAN`.FirstName " +
            "FROM `GUARDIAN` " +
            "INNER JOIN `ACCOUNT` ON `ACCOUNT`.GuardianID = `GUARDIAN`.GuardianID " +
            "WHERE `ACCOUNT`.Username = @Username;";
        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                try
                {
                    con.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            reader.Read();
                            firstName = reader["FirstName"].ToString();
                        }
                        else
                        {
                            Console.WriteLine("The first name does not exist.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        return firstName;
    }

    public IActionResult OnPost()
    {
        string inputUsername = Request.Form["loginFormUsername"].ToString();
        string inputPassword = Request.Form["loginFormPassword"].ToString();
        List<GuardianLoginModel> login = new List<GuardianLoginModel>();

        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            string query =
                "SELECT `GUARDIAN`.GuardianID, `GUARDIAN`.UserTypeID, ACCOUNT.Username, ACCOUNT.Password FROM `GUARDIAN` INNER JOIN (ACCOUNT) ON (ACCOUNT.GuardianID=`GUARDIAN`.GuardianID) WHERE `ACCOUNT`.Username = @Username;";
            //string query = "SELECT UserID, Username, Password FROM ACCOUNT WHERE Username = @Username";
            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Username", inputUsername);
                try
                {
                    con.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                GuardianLoginModel loginItem = new GuardianLoginModel
                                {
                                    Role = Convert.ToInt32(reader["UserTypeID"].ToString()),
                                    GuardianID = Convert.ToInt32(reader["GuardianID"].ToString()),
                                    Username = reader["Username"].ToString(),
                                    Password = reader["Password"].ToString()
                                };
                                login.Add(loginItem);
                            }
                        }
                        else
                        {
                            Console.WriteLine("The username does not exist.");
                            return null;
                        }
                    }
                }
                catch (Exception ex)
                {
                    //Console.WriteLine("Authentication failed. Redirecting to error page.");
                    Console.WriteLine(ex.Message);
                    return RedirectToPage("/Error");
                }
            }

            if (login.Count <= 0)
            {
                return RedirectToPage("/Index");
            }

            if (login[0].Role > _UserType.Guardian)
            {
                Console.WriteLine("You do not have sufficient privileges to access this page.");
                return RedirectToPage("/Index");
            }

            if (new HashAlgorithm().GetMD5Hash(inputPassword) != login[0].Password)
            {
                Console.WriteLine("Authentication failed! The password is incorrect.");
                return RedirectToPage("/Index");
            }

            TempData["GuardianAuthenticationStatus"] = "true";
            TempData["GuardianFirstName"] = getFirstName(login[0].Username);
            Console.WriteLine(getFirstName(login[0].Username));
            TempData["GuardianID"] = login[0].GuardianID;
            TempData.Keep();
            Console.WriteLine("Authentication successful!");
            return RedirectToPage("/Guardian/EnrolledChildren");
        }
    }
    public IActionResult OnPostLogout()
    {
        TempData["GuardianAuthenticationStatus"] = "false";
        TempData.Remove("GuardianFirstName");
        TempData.Remove("GuardianID");
        TempData.Keep();
        return RedirectToPage("Login");
    }
}