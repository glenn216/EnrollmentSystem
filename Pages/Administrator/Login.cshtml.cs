using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace EnrollmentSystem.Pages;

public class LoginModel : PageModel
{
    private int Role { get; set; }
    private string Username { get; set; }
    private string Password { get; set; }

    public void OnGet()
    {
    }

    private string getFirstName(string username)
    {
        string firstName = null;

        string query =
            "SELECT `ADMINISTRATOR`.FirstName " +
            "FROM `ADMINISTRATOR` " +
            "INNER JOIN `ACCOUNT` ON `ACCOUNT`.AdminID = `ADMINISTRATOR`.AdminID " +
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
        List<LoginModel> login = new List<LoginModel>();

        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            string query =
                "SELECT `ADMINISTRATOR`.AdminID, `ADMINISTRATOR`.UserTypeID, ACCOUNT.Username, ACCOUNT.Password FROM `ADMINISTRATOR` INNER JOIN (ACCOUNT) ON (ACCOUNT.AdminID=`ADMINISTRATOR`.AdminID) WHERE `ACCOUNT`.Username = @Username;";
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
                                LoginModel loginItem = new LoginModel
                                {
                                    Role = Convert.ToInt32(reader["UserTypeID"].ToString()),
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

            if (login[0].Role > _UserType.Administrator)
            {
                Console.WriteLine("You do not have sufficient privileges to access this page.");
                return RedirectToPage("/Index");
            }

            if (new HashAlgorithm().GetMD5Hash(inputPassword) != login[0].Password)
            {
                Console.WriteLine("Authentication failed! The password is incorrect.");
                return RedirectToPage("/Index");
            }

            TempData["AuthenticationStatus"] = "true";
            TempData["Name"] = getFirstName(login[0].Username);
            TempData.Keep();
            Console.WriteLine("Authentication successful!");
            return RedirectToPage("/Administrator/Applicants");
        }
    }
}