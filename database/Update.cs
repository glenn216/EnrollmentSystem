using MySql.Data.MySqlClient;

namespace EnrollmentSystem;

public class Update
{
    public void Guardian(MySqlConnection con, _Guardian guardian, long studentID, int GuardianID)
    {
        using (MySqlCommand cmd = new MySqlCommand(Query.Update.GUARDIAN, con))
        {
            // Guardian Information
            cmd.Parameters.AddWithValue("@StudentID", studentID);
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

    public void ExistingGuardian(MySqlConnection con, _Guardian guardian, int GuardianID)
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

    public void Address(MySqlConnection con, _Address address, long studentID, int AddressID)
    {
        using (MySqlCommand cmd = new MySqlCommand(Query.Update.ADDRESS, con))
        {
            // Guardian Information
            cmd.Parameters.AddWithValue("@StudentID", studentID);
            cmd.Parameters.AddWithValue("@AddressID", AddressID);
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
                    Console.WriteLine("Address updated successfully.");
                }
                else
                {
                    Console.WriteLine("Address update failed.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Address update failed.");
                Console.WriteLine(ex.Message);
            }
        }
    }

    public void ExistingAddress(MySqlConnection con, _Address address, int AddressID)
    {
        using (MySqlCommand cmd = new MySqlCommand(Query.Update.EXISTING_ADDRESS, con))
        {
            // Address Information
            cmd.Parameters.AddWithValue("@AddressnID", AddressID);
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
                    Console.WriteLine("Address updated successfully.");
                }
                else
                {
                    Console.WriteLine("Address update failed.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Address update failed.");
                Console.WriteLine(ex.Message);
            }
        }
    }

    public void Student(MySqlConnection con, _Student student)
    {
        // Student Information
        using (MySqlCommand cmd = new MySqlCommand(Query.Update.STUDENT, con))
        {
            // Student Information
            cmd.Parameters.AddWithValue("@StudentID", student.StudentID);
            cmd.Parameters.AddWithValue("@FirstName", student.FirstName);
            cmd.Parameters.AddWithValue("@MiddleName", student.MiddleName);
            cmd.Parameters.AddWithValue("@LastName", student.LastName);
            cmd.Parameters.AddWithValue("@Gender", student.Gender);
            cmd.Parameters.AddWithValue("@Status", student.Status);
            cmd.Parameters.AddWithValue("@Citizenship", student.Citizenship);
            cmd.Parameters.AddWithValue("@Birthday", student.Birthday);
            cmd.Parameters.AddWithValue("@Birthplace", student.Birthplace);
            cmd.Parameters.AddWithValue("@Religion", student.Religion);
            // try
            //{
            int affectedRows = cmd.ExecuteNonQuery();
            if (affectedRows > 0)
            {
                Console.WriteLine("Student information updated successfully.");
                //return new Retrieve().StudentID(con, student);
            }
            else
            {
                Console.WriteLine("Student information update failed.");
                // return 0;
            }
            /* }
             catch (Exception ex)
             {
                 Console.WriteLine(ex.Message);
                 // return 0;
             }*/
        }
    }

    public void GradeLevelAndSchoolYear(MySqlConnection con, _Registration registration)
    {
        Console.WriteLine("Year level: " + registration.YearLevel);

        using (MySqlCommand cmd = new MySqlCommand(Query.Update.GRADE_LEVEL_AND_SCHOOLYEAR, con))
        {
            // Guardian Information
            cmd.Parameters.AddWithValue("@RegistrationID", registration.RegistrationID);
            Console.WriteLine(registration.RegistrationID);
            cmd.Parameters.AddWithValue("@LevelID", registration.LevelID);
            Console.WriteLine(registration.LevelID);
            cmd.Parameters.AddWithValue("@SchoolYear", registration.SchoolYear);
            Console.WriteLine(registration.SchoolYear);
            try
            {
                int affectedRows = cmd.ExecuteNonQuery();
                if (affectedRows > 0)
                {
                    Console.WriteLine("Grade level and School year updated successfully.");
                }
                else
                {
                    Console.WriteLine("Grade level and School year update failed.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Grade level and School year update failed.");
                Console.WriteLine(ex.Message);
            }
        }
    }
}