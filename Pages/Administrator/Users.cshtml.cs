using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace EnrollmentSystem.Pages;

public class UsersModel : PageModel
{
    public List<UsersModel> Account = new List<UsersModel>();
    public string UserID { get; set; }
    public string Type { get; set; }
    public string Username { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public void OnGet()
    {
        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            string query = "SELECT `USER`.UserID, USERTYPE.Type, ACCOUNT.Username, FirstName, LastName, Email FROM `USER` LEFT JOIN (ACCOUNT, USERTYPE) ON (ACCOUNT.UserID=`USER`.UserID) AND (USERTYPE.UserTypeID=`USER`.UserTypeID);";
            
            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@UserID", UserID);
                cmd.Parameters.AddWithValue("@Type", Type);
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