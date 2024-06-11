using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace EnrollmentSystem.Pages;

public class UsersModel : PageModel
{
    public List<UsersModel> Account = new List<UsersModel>();
    public int UserID { get; set; }
    public int AccountID { get; set; }
    public string Type { get; set; }
    public string Username { get; set; }
    public string FirstName { get; set; }
    public string MiddleName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    [BindProperty] public int SelectedAccountID { get; set; }

    public void OnGet()
    {
        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            string query =
                @"SELECT `ADMINISTRATOR`.AdminID, ACCOUNT.AccountID, USERTYPE.Type, ACCOUNT.Username, FirstName, MiddleName, LastName, Email " +
                "FROM `ADMINISTRATOR` " +
                "LEFT JOIN ACCOUNT ON ACCOUNT.AdminID = `ADMINISTRATOR`.AdminID " +
                "LEFT JOIN USERTYPE ON USERTYPE.UserTypeID = `ADMINISTRATOR`.UserTypeID " +
                "UNION " +
                "SELECT `GUARDIAN`.GuardianID, ACCOUNT.AccountID, USERTYPE.Type, ACCOUNT.Username, FirstName, MiddleName, LastName, Email " +
                "FROM `GUARDIAN` " +
                "LEFT JOIN ACCOUNT ON ACCOUNT.GuardianID = `GUARDIAN`.GuardianID " +
                "LEFT JOIN USERTYPE ON USERTYPE.UserTypeID = `GUARDIAN`.UserTypeID;";
            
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
                                UsersModel accountItem = new UsersModel
                                {
                                    AccountID = Convert.ToInt32(reader["AccountID"].ToString()),
                                    Username = reader["Username"].ToString(),
                                    Type = reader["Type"].ToString(),
                                    FirstName = reader["FirstName"].ToString(),
                                    MiddleName = reader["MiddleName"].ToString(),
                                    LastName = reader["LastName"].ToString(),
                                    Email = reader["Email"].ToString(),
                                };
                                Account.Add(accountItem);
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
    public IActionResult OnPostLogout()
    {
        TempData["AuthenticationStatus"] = "false";
        TempData.Remove("Name");
        TempData.Keep();
        return RedirectToPage("Login");
    }

    public async Task<IActionResult> OnPostEditAsync(int id)

    {
        // Edit account logic here
        TempData["AccountID"] = Convert.ToInt32(Request.Form["SelectedAccountID"]);
        TempData.Keep();
        return RedirectToPage("ViewStudentInformation");
    }
    public IActionResult OnPostDelete()
    {
        string query = "DELETE FROM ACCOUNT WHERE AccountID = @AccountID;";
        SelectedAccountID = Convert.ToInt32(Request.Form["SelectedAccountID"]);
        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@AccountID", SelectedAccountID);
                try
                {
                    con.Open();
                    int affectedRows = cmd.ExecuteNonQuery();
                    if (affectedRows > 0)
                    {
                        Console.WriteLine("Account deleted successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Account not found or deletion failed.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        return RedirectToPage("./Users");
    }
}