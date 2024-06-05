using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace EnrollmentSystem.Pages;

public class LoginModel : PageModel
{
    public string Username { get; set; }
    public string Password { get; set; }

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        string inputUsername = Request.Form["loginFormUsername"].ToString();
        string inputPassword = Request.Form["loginFormPassword"].ToString();
        List<LoginModel> login = new List<LoginModel>();

        string constr = "Server=localhost;database=testDB;user=root;password=Password@123;";

        using (MySqlConnection con = new MySqlConnection(constr))
        {
            string query = "SELECT Username, Password FROM ACCOUNT WHERE Username = @Username";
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
                catch
                {
                    Console.WriteLine("Authentication failed. Redirecting to error page.");
                    return RedirectToPage("/Error");
                }
            }

            if (login.Count <= 0) return RedirectToPage("/Index");
            string hashedPass = MD5Hash(inputPassword);

            if (hashedPass != login[0].Password)
            {
                Console.WriteLine("Authentication failed! The password is incorrect.");
                //return null;
            }
            else
            {
                Console.WriteLine("Authentication successful!");
                return RedirectToPage("/Administrator/Dashboard");
            }

            return RedirectToPage("/Index");
        }
    }

    public static string MD5Hash(string input)
    {
        using (MD5CryptoServiceProvider md5provider = new MD5CryptoServiceProvider())
        {
            byte[] bytes = md5provider.ComputeHash(Encoding.UTF8.GetBytes(input));
            StringBuilder hash = new StringBuilder();

            for (int i = 0; i < bytes.Length; i++)
            {
                hash.Append(bytes[i].ToString("x2"));
            }

            return hash.ToString();
        }
    }
}