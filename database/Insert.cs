using MySql.Data.MySqlClient;

namespace EnrollmentSystem;

public class Insert
{
    public void Registration(MySqlConnection con, long studentID, string RegistrationDate, int LevelID, string SchoolYear, int Classification)
    {
        // course information insertion
        string query = "INSERT INTO `REGISTRATION` (StudentID, ClassificationID, RegistrationDate, LevelID, Year) " +
                       "VALUES (@StudentID, @ClassificationID, @RegistrationDate, @LevelID, @Year)";

        using (MySqlCommand cmd = new MySqlCommand(query, con))
        {
            // Student Information
            cmd.Parameters.AddWithValue("@StudentID", studentID);
            cmd.Parameters.AddWithValue("@ClassificationID", Classification);
            cmd.Parameters.AddWithValue("@RegistrationDate", RegistrationDate);
            cmd.Parameters.AddWithValue("@LevelID", LevelID);
            cmd.Parameters.AddWithValue("@Year", SchoolYear);

            try
            {
                int affectedRows = cmd.ExecuteNonQuery();
                if (affectedRows > 0)
                {
                    Console.WriteLine("Registration inserted successfully.");
                }
                else
                {
                    Console.WriteLine("Registration insertion failed.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
    public void Student(MySqlConnection con, int addressID, int guardianID, _Student student)
    {
        // Student Information
        using (MySqlCommand cmd = new MySqlCommand(Query.Insert.STUDENT, con))
        {
            // Student Information
            cmd.Parameters.AddWithValue("@AddressID", addressID);
            cmd.Parameters.AddWithValue("@GuardianID", guardianID);
            cmd.Parameters.AddWithValue("@UserTypeID", _UserType.Student);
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
                int affectedRows = cmd.ExecuteNonQuery();
                if (affectedRows > 0)
                {
                    Console.WriteLine("Student inserted successfully.");
                    //return new Retrieve().StudentID(con, student);
                }
                else
                {
                    Console.WriteLine("Student insertion failed.");
                   // return 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
               // return 0;
            }
        }
    }

    public void Guardian(MySqlConnection con, _Guardian guardian)
    {
        using (MySqlCommand cmd = new MySqlCommand(Query.Insert.GUARDIAN, con))
        {
            // Guardian Information
            cmd.Parameters.AddWithValue("@UserTypeID", _UserType.Guardian);
            cmd.Parameters.AddWithValue("@FirstName", guardian.FirstName);
            cmd.Parameters.AddWithValue("@MiddleName", guardian.MiddleName);
            cmd.Parameters.AddWithValue("@LastName", guardian.LastName);
            cmd.Parameters.AddWithValue("@Relationship", guardian.Relationship);
            cmd.Parameters.AddWithValue("@Birthday", guardian.Birthday);
            cmd.Parameters.AddWithValue("@Religion", guardian.Religion);
            // Contact Information
            cmd.Parameters.AddWithValue("@Phone", guardian.Phone);
            cmd.Parameters.AddWithValue("@Email", guardian.Email);
            try
            {
                int affectedRows = cmd.ExecuteNonQuery();
                if (affectedRows > 0)
                {
                    Console.WriteLine("Guardian inserted successfully.");
                }
                else
                {
                    Console.WriteLine("Guardian insertion failed.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Guadrian insertion failed.");
                Console.WriteLine(ex.Message);
            }
        }
    }
    public void Address(MySqlConnection con, _Address address)
    {
        using (MySqlCommand cmd = new MySqlCommand(Query.Insert.ADDRESS, con))
        {
            // Address
            cmd.Parameters.AddWithValue("@AddressID", address.AddressID);
            cmd.Parameters.AddWithValue("@Street", address.Street);
            cmd.Parameters.AddWithValue("@Barangay", address.Barangay);
            cmd.Parameters.AddWithValue("@City", address.City);
            cmd.Parameters.AddWithValue("@Province", address.Province);
            cmd.Parameters.AddWithValue("@ZipCode", address.ZipCode);
            try
            {
                int affectedRows = cmd.ExecuteNonQuery();
                if (affectedRows > 0)
                {
                    Console.WriteLine("Address inserted successfully.");
                }
                else
                {
                    Console.WriteLine("Address insertion failed.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}