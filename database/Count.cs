using MySql.Data.MySqlClient;

namespace EnrollmentSystem;

public class Count
{
    public int GuardianID(MySqlConnection con, int GuardianID)
    {
        using (MySqlCommand cmd = new MySqlCommand(Query.Count.GUARDIAN_ID, con))
        {
            cmd.Parameters.AddWithValue("@GuardianID", GuardianID);
            
            try
            {
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    Console.WriteLine("The GuardianID count is " + result);
                    return Convert.ToInt32(result.ToString());
                }
                else
                {
                    Console.WriteLine("The guardian's personal information does not return any rows.");
                    return -1;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
    
    public int AddressID(MySqlConnection con, int AddressID)
    {
        using (MySqlCommand cmd = new MySqlCommand(Query.Count.ADDRESS_ID, con))
        {
            cmd.Parameters.AddWithValue("@AddressID", AddressID);
            
            try
            {
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    Console.WriteLine("The AddressID count is " + result);
                    return Convert.ToInt32(result.ToString());
                }
                else
                {
                    Console.WriteLine("The address' personal information does not return any rows.");
                    return -1;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
    
    public int GuardianAccountID(MySqlConnection con, int GuardianID)
    {
        using (MySqlCommand cmd = new MySqlCommand(Query.Count.GUARDIAN_ACCOUNT_ID, con))
        {
            cmd.Parameters.AddWithValue("@GuardianID", GuardianID);
            
            try
            {
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    Console.WriteLine("The GuardianID FROM ACCOUNT count is " + result);
                    return Convert.ToInt32(result.ToString());
                }
                else
                {
                    Console.WriteLine("The GuardianID FROM ACCOUNT does not return any rows.");
                    return -1;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}