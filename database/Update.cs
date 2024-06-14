using MySql.Data.MySqlClient;

namespace EnrollmentSystem;

public class Update
{
    public void Guardian(MySqlConnection con, Guardian guardian, long studentID, int OldGuardianID, int NewGuardianID)
    {
        using (MySqlCommand cmd = new MySqlCommand(Query.Update.GUARDIAN, con))
        {
            // Guardian Information
            cmd.Parameters.AddWithValue("@NewGuardianID", NewGuardianID);
            cmd.Parameters.AddWithValue("@FirstName", guardian.FirstName);
            cmd.Parameters.AddWithValue("@MiddleName", guardian.MiddleName);
            cmd.Parameters.AddWithValue("@LastName", guardian.LastName);
            cmd.Parameters.AddWithValue("@Relationship", guardian.Relationship);
            cmd.Parameters.AddWithValue("@Birthday", guardian.Birthday);
            cmd.Parameters.AddWithValue("@Religion", guardian.Religion);
            // Contact Information
            cmd.Parameters.AddWithValue("@Phone", guardian.Phone);
            cmd.Parameters.AddWithValue("@Email", guardian.Email);
            cmd.Parameters.AddWithValue("@StudentID", studentID);
            //cmd.Parameters.AddWithValue("@OldGuardianID", OldGuardianID);

            try
            {
                int affectedRows = cmd.ExecuteNonQuery();
                if (affectedRows > 0)
                {
                    Console.WriteLine("Guardian updated successfully.");
                }
                else
                {
                    Console.WriteLine("Guardian update failed.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Guardian update failed.");
                Console.WriteLine(ex.Message);
            }
        }
    }
    public void ExistingGuardian(MySqlConnection con, Guardian guardian, long studentID, int GuardianID)
    {
        using (MySqlCommand cmd = new MySqlCommand(Query.Update.EXISTING_GUARDIAN, con))
        {
            // Guardian Information
            cmd.Parameters.AddWithValue("@GuardianID", GuardianID);
            cmd.Parameters.AddWithValue("@FirstName", guardian.FirstName);
            cmd.Parameters.AddWithValue("@MiddleName", guardian.MiddleName);
            cmd.Parameters.AddWithValue("@LastName", guardian.LastName);
            cmd.Parameters.AddWithValue("@Relationship", guardian.Relationship);
            cmd.Parameters.AddWithValue("@Birthday", guardian.Birthday);
            cmd.Parameters.AddWithValue("@Religion", guardian.Religion);
            // Contact Information
            cmd.Parameters.AddWithValue("@Phone", guardian.Phone);
            cmd.Parameters.AddWithValue("@Email", guardian.Email);
            cmd.Parameters.AddWithValue("@StudentID", studentID);
            try
            {
                int affectedRows = cmd.ExecuteNonQuery();
                if (affectedRows > 0)
                {
                    Console.WriteLine("Guardian updated successfully.");
                }
                else
                {
                    Console.WriteLine("Guardian update failed.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Guardian update failed.");
                Console.WriteLine(ex.Message);
            }
        }
    }
}