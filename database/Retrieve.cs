using MySql.Data.MySqlClient;

namespace EnrollmentSystem;

public class Retrieve
{
    public long StudentID(MySqlConnection con, _Student student)
    {
        using (MySqlCommand cmd = new MySqlCommand(Query.Retrieve.STUDENT_ID, con))
        {
            cmd.Parameters.AddWithValue("@FirstName", student.FirstName);
            cmd.Parameters.AddWithValue("@MiddleName", student.MiddleName);
            cmd.Parameters.AddWithValue("@LastName", student.LastName);
            cmd.Parameters.AddWithValue("@Gender", student.Gender);
            cmd.Parameters.AddWithValue("@Status", student.Status);
            cmd.Parameters.AddWithValue("@Citizenship", student.Citizenship);
            cmd.Parameters.AddWithValue("@Birthday", student.Birthday);
            cmd.Parameters.AddWithValue("@Birthplace", student.Birthplace);
            cmd.Parameters.AddWithValue("@Religion", student.Religion);
            try
            {
                object result = cmd.ExecuteScalar();
                if (result != DBNull.Value)
                {
                    return Convert.ToInt64(result);
                }
                else
                {
                    Console.WriteLine("The student's information does not exist.");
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
    public int GuardianID(MySqlConnection con, _Guardian guardian)
    {
        using (MySqlCommand cmd = new MySqlCommand(Query.Retrieve.GUARDIAN_ID, con))
        {
            cmd.Parameters.AddWithValue("@GuardianFirstName", guardian.FirstName);
            cmd.Parameters.AddWithValue("@GuardianMiddleName", guardian.MiddleName);
            cmd.Parameters.AddWithValue("@GuardianLastName", guardian.LastName);
            cmd.Parameters.AddWithValue("@GuardianRelationship", guardian.Relationship);
            cmd.Parameters.AddWithValue("@GuardianBirthday", guardian.Birthday);
            cmd.Parameters.AddWithValue("@GuardianReligion", guardian.Religion);
            cmd.Parameters.AddWithValue("@GuardianPhone", guardian.Phone);
            cmd.Parameters.AddWithValue("@GuardianEmail", guardian.Email);

            try
            {
                object result = cmd.ExecuteScalar();
                if (result != DBNull.Value)
                {
                    Console.WriteLine("The GuardianID is " + result);
                    return Convert.ToInt32(result.ToString());
                }
                else
                {
                    Console.WriteLine("The guardian's personal information does not exist.");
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
    
    public int GuardianID(MySqlConnection con, long StudentID)
    {
        using (MySqlCommand cmd = new MySqlCommand(Query.Retrieve.GUARDIAN_ID_FROM_STUDENT, con))
        {
            cmd.Parameters.AddWithValue("@StudentID", StudentID);
            try
            {
                object result = cmd.ExecuteScalar();
                if (result != DBNull.Value)
                {
                    Console.WriteLine("The GuardianID is " + result);
                    return Convert.ToInt32(result.ToString());
                }
                else
                {
                    Console.WriteLine("The guardian's personal information does not exist.");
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

    public int AddressID(MySqlConnection con, _Address address)
    {
        using (MySqlCommand cmd = new MySqlCommand(Query.Retrieve.ADDRESS_ID, con))
        {
            cmd.Parameters.AddWithValue("@Street", address.Street);
            cmd.Parameters.AddWithValue("@Barangay", address.Barangay);
            cmd.Parameters.AddWithValue("@City", address.City);
            cmd.Parameters.AddWithValue("@Province", address.Province);
            cmd.Parameters.AddWithValue("@ZipCode", address.ZipCode);
            try
            {
                object result = cmd.ExecuteScalar();
                if (result != DBNull.Value)
                {
                    return Convert.ToInt32(result);
                }
                else
                {
                    Console.WriteLine("The user's address information does not exist.");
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
    public int AddressID(MySqlConnection con, long StudentID)
    {
        using (MySqlCommand cmd = new MySqlCommand(Query.Retrieve.ADDRESS_ID_FROM_STUDENT, con))
        {
            cmd.Parameters.AddWithValue("@StudentID", StudentID);
            try
            {
                object result = cmd.ExecuteScalar();
                if (result != DBNull.Value)
                {
                    return Convert.ToInt32(result);
                }
                else
                {
                    Console.WriteLine("The user's address information does not exist.");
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

    public int ClassificationID(MySqlConnection con, int registrationID)
    {
        const string query =
            "SELECT ClassificationID FROM `REGISTRATION` WHERE RegistrationID = @RegistrationID";
        using (MySqlCommand cmd = new MySqlCommand(query, con))
        {
            cmd.Parameters.AddWithValue("@registrationID", registrationID);
            
            object result = cmd.ExecuteScalar();

            if (result != DBNull.Value)
            {
                Console.WriteLine($"Classification ID {result} is found.");
                return Convert.ToInt32(result);
            }
            else
            {
                Console.WriteLine("Classification ID not found.");
                return 0;
            }
        }
    }
    public int RegistrationID(MySqlConnection con, long studentID, string yearLevel, string schoolYear)
    {
            using (MySqlCommand cmd = new MySqlCommand(Query.Retrieve.REGISTRATION_ID, con))
            {
                cmd.Parameters.AddWithValue("@StudentID", studentID);
                cmd.Parameters.AddWithValue("@Level", yearLevel);
                cmd.Parameters.AddWithValue("@Year", schoolYear);

                object result = cmd.ExecuteScalar();

                if (result != DBNull.Value)
                {
                    Console.WriteLine($"Registration ID {result} is found.");
                    return Convert.ToInt32(result);
                }
                else
                {
                    Console.WriteLine("Registration ID not found.");
                    return 0;
                }
            }
    }

    public bool SchoolForm10Status(MySqlConnection con, int  registrationID)
    {
        // check if there is an existing registration record with the same values
        const string query =
            "SELECT SchoolForm10 FROM `REGISTRATION` WHERE RegistrationID = @RegistrationID";

        using (MySqlCommand cmd = new MySqlCommand(query, con))
        {
            cmd.Parameters.AddWithValue("@RegistrationID", registrationID);
            
            object result = cmd.ExecuteScalar();

            if (result != DBNull.Value)
            {
                if (Convert.ToInt32(result) > 0)
                {
                    Console.WriteLine("SchoolForm already exists.");
                    return true;
                }
                else
                {
                    return false;
                }
                
            }
            else
            {
                return false;
            }
        }
    }
    public bool BirthCertificateStatus(MySqlConnection con, int  registrationID)
    {
        // check if there is an existing registration record with the same values
        const string query =
            "SELECT BirthCertificate FROM `REGISTRATION` WHERE RegistrationID = @RegistrationID";

        using (MySqlCommand cmd = new MySqlCommand(query, con))
        {
            cmd.Parameters.AddWithValue("@RegistrationID", registrationID);

            object result = cmd.ExecuteScalar();

            if (result != DBNull.Value)
            {
                if (Convert.ToInt32(result) > 0)
                {
                    Console.WriteLine("BirthCertificate already exists.");
                    return true;
                }
                else
                {
                    return false;
                }
                
            }
            else
            {
                return false;
            }
        }
    }
    public bool ReportCardStatus(MySqlConnection con, int  registrationID)
    {
        // check if there is an existing registration record with the same values
        const string query =
            "SELECT ReportCard FROM `REGISTRATION` WHERE RegistrationID = @RegistrationID";

        using (MySqlCommand cmd = new MySqlCommand(query, con))
        {
            cmd.Parameters.AddWithValue("@RegistrationID", registrationID);

            object result = cmd.ExecuteScalar();

            if (result != DBNull.Value)
            {
                Console.WriteLine("ReportCard already exists.");
                return true;
            }
            else
            {
                return false;
            }
        }
    }
    public bool isRegistrationExisting(MySqlConnection con, long studentID, string RegistrationDate, int LevelID, string SchoolYear)
    {
        // check if there is an existing registration record with the same values
        const string query =
            "SELECT COUNT(*) FROM `REGISTRATION` WHERE StudentID = @StudentID AND RegistrationDate = @RegistrationDate AND Year = @Year";

        using (MySqlCommand cmd = new MySqlCommand(query, con))
        {
            cmd.Parameters.AddWithValue("@StudentID", studentID);
            cmd.Parameters.AddWithValue("@RegistrationDate", RegistrationDate);
            cmd.Parameters.AddWithValue("@LevelID", LevelID);
            cmd.Parameters.AddWithValue("@Year", SchoolYear);

            int count = Convert.ToInt32(cmd.ExecuteScalar());

            if (count > 0)
            {
                Console.WriteLine("Registration already exists.");
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}