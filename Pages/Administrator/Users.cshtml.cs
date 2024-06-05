using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace EnrollmentSystem.Pages;

public class UsersModel : PageModel
{
    public List<UsersModel> Account = new List<UsersModel>();
    public string UserID { get; set; }
    public string Username { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    private const string constr = "Server=localhost;database=testDB;user=root;password=Password@123;";
    public void OnGet()
    {
        using (MySqlConnection con = new MySqlConnection(constr))
        {
            string query = "SELECT ACCOUNT.Username, FirstName, LastName, Email, `USER`.UserID FROM `USER` LEFT JOIN (ACCOUNT) ON (ACCOUNT.UserID=`USER`.UserID);";
            //string query = "SELECT Username FROM ACCOUNT";
            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@UserID", UserID);
                cmd.Parameters.AddWithValue("@Username", Username);
                cmd.Parameters.AddWithValue("@FirstName", FirstName);
                cmd.Parameters.AddWithValue("@LastName", LastName);
                cmd.Parameters.AddWithValue("@Email", Email);
                try
                {
                    con.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                UsersModel accountItem = new UsersModel
                                {
                                    UserID = reader["UserID"].ToString(),
                                    Username = reader["Username"].ToString(),
                                    FirstName = reader["FirstName"].ToString(),
                                    LastName = reader["LastName"].ToString(),
                                    Email = reader["Email"].ToString(),
                                };
                                Account.Add(accountItem);
                            }
                        }
                        else
                        {
                            Console.WriteLine("The username does not exist.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    //Console.WriteLine("Authentication failed. Redirecting to error page.");
                    Console.WriteLine(ex.Message);
                }
            }
        }
    }
}