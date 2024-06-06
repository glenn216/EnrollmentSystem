using System.ComponentModel.DataAnnotations;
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

    public IActionResult OnPost()
    {
        string inputUsername = Request.Form["loginFormUsername"].ToString();
        string inputPassword = Request.Form["loginFormPassword"].ToString();
        List<LoginModel> login = new List<LoginModel>();

        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            string query = "SELECT `USER`.UserID, USERTYPE.UserTypeID, ACCOUNT.Username, ACCOUNT.Password FROM `USER` LEFT JOIN (ACCOUNT, USERTYPE) ON (ACCOUNT.UserID=`USER`.UserID) AND (USERTYPE.UserTypeID=`USER`.UserTypeID);";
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
                                    Role = Convert.ToInt32(reader["UserTypeID"]),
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

            if (Role <= UserType.Administrator) 
            {
                Console.WriteLine("You do not have sufficient privileges to access this page.");
                return RedirectToPage("/Index");
            }

            if (HashAlgorithm.GetMD5Hash(inputPassword) != login[0].Password) 
            {
                Console.WriteLine("Authentication failed! The password is incorrect.");
                return RedirectToPage("/Index");
            }

            Console.WriteLine("Authentication successful!");
            return RedirectToPage("/Administrator/Dashboard");
        }
    }
}