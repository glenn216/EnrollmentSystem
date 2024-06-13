using MySql.Data.MySqlClient;

namespace EnrollmentSystem;

public class Retrieve
{
    public long StudentID(MySqlConnection con, Student student)
    {
        // retrieve StudentID
        const string query =
            "SELECT StudentID FROM `STUDENT` WHERE FirstName=@FirstName AND MiddleName=@MiddleName AND LastName=@LastName AND Gender=@Gender AND Status=@Status AND Citizenship=@Citizenship AND Birthday=@Birthday AND Birthplace=@Birthplace AND Religion=@Religion;";

        using (MySqlCommand cmd = new MySqlCommand(query, con))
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
                if (result != null)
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
    public int GuardianID(MySqlConnection con, Guardian guardian)
    {
        // retrieve UserID
        const string query =
            "SELECT GuardianID FROM `GUARDIAN` WHERE FirstName=@GuardianFirstName AND MiddleName=@GuardianMiddleName AND LastName=@GuardianLastName AND Relationship=@GuardianRelationship AND Birthday=@GuardianBirthday AND Religion=@GuardianReligion AND Phone=@GuardianPhone AND Email=@GuardianEmail;";

        using (MySqlCommand cmd = new MySqlCommand(query, con))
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
                if (result != null)
                {
                    Console.WriteLine("The GuardianID is " + result);
                    return Convert.ToInt32(result);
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

    public int AddressID(MySqlConnection con, Address address)
    {
        // retrieve AddressID
        const string query =
            "SELECT AddressID FROM `ADDRESS` WHERE Street=@Street AND Barangay=@Barangay AND City=@City AND Province=@Province AND ZipCode=@ZipCode;";

        using (MySqlCommand cmd = new MySqlCommand(query, con))
        {
            cmd.Parameters.AddWithValue("@Street", address.Street);
            cmd.Parameters.AddWithValue("@Barangay", address.Barangay);
            cmd.Parameters.AddWithValue("@City", address.City);
            cmd.Parameters.AddWithValue("@Province", address.Province);
            cmd.Parameters.AddWithValue("@ZipCode", address.ZipCode);
            try
            {
                object result = cmd.ExecuteScalar();
                if (result != null)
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
    public int RegistrationID(MySqlConnection con, long studentID, string yearLevel, string schoolYear)
    {
        const string query =
            "SELECT REGISTRATION.RegistrationID FROM REGISTRATION INNER JOIN LEVEL ON REGISTRATION.LevelID = LEVEL.LevelID WHERE StudentID = @StudentID AND LEVEL.Level = @Level AND REGISTRATION.Year = @Year;";

            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@StudentID", studentID);
                cmd.Parameters.AddWithValue("@Level", yearLevel);
                cmd.Parameters.AddWithValue("@Year", schoolYear);

                object result = cmd.ExecuteScalar();

                if (result != null)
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
}