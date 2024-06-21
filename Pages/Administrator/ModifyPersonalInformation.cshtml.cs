using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace EnrollmentSystem.Pages;

public class ModifyStudentInformationModel : PageModel
{
    [BindProperty, DisplayFormat(DataFormatString = "{0:MM-dd-yyyy}", ApplyFormatInEditMode = true)]
    public string GuardianBirthday { get; set; }

    [BindProperty, DisplayFormat(DataFormatString = "{0:MM-dd-yyyy}", ApplyFormatInEditMode = true)]
    public string Birthday { get; set; }

    [BindProperty] public string YearLevel { get; set; }
    [BindProperty] public string SchoolYear { get; set; }
    
    [BindProperty] public bool SchoolForm10Status { get; set; }
    [BindProperty] public bool BirthCertificateStatus { get; set; }
    [BindProperty] public bool ReportCardStatus { get; set; }
    [BindProperty] public string Classification { get; set; }

    public List<ViewPersonalInformationModel> StudentInformation = new List<ViewPersonalInformationModel>();
    public List<ViewPersonalInformationModel> GuardianInformation = new List<ViewPersonalInformationModel>();
    public List<ViewPersonalInformationModel> AddressInformation = new List<ViewPersonalInformationModel>();
    public List<ViewPersonalInformationModel> RegistrationInformation = new List<ViewPersonalInformationModel>();
    
    _Student student;
    _Guardian guardian;
    _Registration registration;
    _Address address;

    public async Task<IActionResult> OnGet()
    {
        if (TempData.ContainsKey("StudentID"))
        {
            student.StudentID = Convert.ToInt64(TempData["StudentID"].ToString());
            registration.YearLevel = TempData["YearLevel"].ToString();
            registration.SchoolYear = TempData["SchoolYear"].ToString();
            TempData.Keep();
            YearLevel = registration.YearLevel;
            SchoolYear = TempData["SchoolYear"].ToString();

            // registration. TempData["GradeLevel"]
            // TempData.Remove("StudentID");
            //TempData.Remove("YearLevel");
            //TempData.Remove("SchoolYear");
            InitializeStudentInformation();
            InitializeGuardianInformation();
            InitializeAddressInformation();
            InitializeRegistrationDate();


            // Guardian's Information
            guardian.FirstName = GuardianInformation.FirstOrDefault()?.GuardianFirstName;
            guardian.MiddleName = GuardianInformation.FirstOrDefault()?.GuardianMiddleName;
            guardian.LastName = GuardianInformation.FirstOrDefault()?.GuardianLastName;
            guardian.Relationship = GuardianInformation.FirstOrDefault()?.GuardianRelationship;
            guardian.Birthday = GuardianInformation.FirstOrDefault()?.GuardianBirthday;
            guardian.Religion = GuardianInformation.FirstOrDefault()?.GuardianReligion;
            //Guardian's Contact Information
            guardian.Phone = Convert.ToInt64(GuardianInformation.FirstOrDefault()?.GuardianPhone);
            guardian.Email = GuardianInformation.FirstOrDefault()?.GuardianEmail;
            using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
            {
                con.Open();
                TempData["GuardianID"] = new Retrieve().GuardianID(con, guardian);
                TempData.Keep();
                
                int registrationID = new Retrieve().RegistrationID
                (
                    con,
                    student.StudentID,
                    registration.YearLevel,
                    registration.SchoolYear
                );
                if (new Retrieve().ClassificationID(con, registrationID) == 1)
                {
                    Classification = "old";
                    ReportCardStatus = new Retrieve().ReportCardStatus(con, registrationID);
                }
                else
                {
                    Classification = "new";
                    SchoolForm10Status = new Retrieve().SchoolForm10Status(con, registrationID);
                    BirthCertificateStatus = new Retrieve().BirthCertificateStatus(con, registrationID);
                }
            }
        }
        else
        {
            return RedirectToPage("./EnrolledStudents");
        }

        return null;
    }
    public IActionResult OnPostLogout()
    {
        TempData["AuthenticationStatus"] = "false";
        TempData.Remove("Name");
        TempData.Keep();
        return RedirectToPage("Login");
    }
    public void InitializeRegistrationDate()
    {
        string query = "SELECT RegistrationDate FROM REGISTRATION WHERE RegistrationID=@RegistrationID";
        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                con.Open();
                int registrationID = new Retrieve().RegistrationID
                (
                    con,
                    student.StudentID,
                    registration.YearLevel,
                    registration.SchoolYear);
                cmd.Parameters.AddWithValue("@RegistrationID", registrationID);
                try
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                ViewPersonalInformationModel personalInformationItem = new ViewPersonalInformationModel
                                {
                                    RegistrationDate = ((DateTime)reader["RegistrationDate"]).ToString("yyyy-MM-dd")
                                };
                                RegistrationInformation.Add(personalInformationItem);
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

    /// <summary>
    /// Identify whether an existing guardian information record exists.
    /// If one exists, then reuse the existing record. Otherwise, use the
    /// current record. However, if the guardian exists in more than one (1)
    /// record, create a new guardian entry in the database. 
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> OnPostSaveGuardianInformationAsync()
    {
        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            con.Open();
            int oldGuardianID = Convert.ToInt32(TempData["GuardianID"].ToString());
            student.StudentID = Convert.ToInt64(TempData["StudentID"].ToString());
            int count = new Count().GuardianID(con, oldGuardianID);
            Console.WriteLine($"There are {count} number of rows.");

            // Guardian's Information
            guardian.FirstName = Request.Form["inputGuardianFirstName"];
            guardian.MiddleName = Request.Form["inputGuardianMiddleName"];
            guardian.LastName = Request.Form["inputGuardianLastName"];
            guardian.Relationship = Request.Form["inputGuardianRelationship"];
            guardian.Birthday = Request.Form["inputGuardianBirthday"];
            guardian.Religion = Request.Form["inputGuardianReligion"];
            //Guardian's Contact Information
            guardian.Phone = Convert.ToInt64(Request.Form["inputGuardianPhone"]);
            guardian.Email = Request.Form["inputGuardianEmail"];

            int NewGuardianID = new Retrieve().GuardianID(con, guardian);

            if (count == 1)
            {
                if (NewGuardianID == -1)
                {
                    Console.WriteLine($"No new guardian is inserted, ID:  {oldGuardianID}");
                    Console.WriteLine(
                        $"UPDATE STUDENT SET GuardianID = {NewGuardianID} WHERE StudentID = {student.StudentID};");
                    new Update().ExistingGuardian(con, guardian, oldGuardianID);
                    Console.WriteLine("Updating student information (if)");
                }
                else
                {
                    Console.WriteLine($"An existing guardian is used, ID:  {NewGuardianID}");
                    Console.WriteLine(
                        $"UPDATE STUDENT SET GuardianID = {NewGuardianID} WHERE StudentID = {student.StudentID} AND GuardianID = {oldGuardianID};");
                    new Update().Guardian(con, guardian, student.StudentID, NewGuardianID);
                }
            }
            else if (count > 1)
            {
                Console.WriteLine("The guardian count is " + count);
                new Insert().Guardian(con, guardian);
                NewGuardianID = new Retrieve().GuardianID(con, guardian);
                Console.WriteLine($"A new guardian is inserted, ID:  {NewGuardianID}");
                Console.WriteLine(
                    $"UPDATE STUDENT SET GuardianID = {NewGuardianID} WHERE StudentID = {student.StudentID} AND GuardianID = {oldGuardianID};");
                new Update().Guardian(con, guardian, student.StudentID, NewGuardianID);
                Console.WriteLine("Updating student information (else if)");
            }
        }

        return RedirectToPage("./ModifyPersonalInformation");
    }

    // Save Grade and School Year
    public async Task<IActionResult> OnPostSaveGradeAndSchoolYearAsync()
    {
        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            con.Open();
            student.StudentID = Convert.ToInt64(TempData["StudentID"].ToString());
            _Registration registration = default;
            string YearLevel = TempData["YearLevel"].ToString();

            string SchoolYear = TempData["SchoolYear"].ToString();

            registration = new _Registration
            {
                RegistrationID = new Retrieve().RegistrationID(con, student.StudentID, YearLevel, SchoolYear),
                LevelID = Convert.ToInt32(Request.Form["inputYearLevel"]),
                SchoolYear = Request.Form["inputSchoolYear"]
            };
            string yearLevel;
            YearLevel = Request.Form["inputYearLevel"];
            if (YearLevel == "1")
            {
                TempData["YearLevel"] = "Grade 1";
            }
            else if (YearLevel == "2")
            {
                TempData["YearLevel"] = "Grade 2";
            }
            else if (YearLevel == "3")
            {
                TempData["YearLevel"] = "Grade 3";
            }
            else if (YearLevel == "4")
            {
                TempData["YearLevel"] = "Grade 4";
            }
            else if (YearLevel == "5")
            {
                TempData["YearLevel"] = "Grade 5";
            }
            else if (YearLevel == "6")
            {
                TempData["YearLevel"] = "Grade 6";
            }
            new Update().GradeLevelAndSchoolYear(con, registration);
            TempData.Remove("SchoolYear");
            SchoolYear = Request.Form["inputSchoolYear"];
            TempData["SchoolYear"] = SchoolYear;
            TempData.Keep();
        }

        return RedirectToPage("./ModifyPersonalInformation");
    }


    public async Task<IActionResult> OnPostSaveAddressInformationAsync()
    {
        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            con.Open();
            student.StudentID = Convert.ToInt64(TempData["StudentID"].ToString());
            int oldAddressID = new Retrieve().AddressID(con, student.StudentID);

            int count = new Count().AddressID(con, oldAddressID);
            Console.WriteLine($"There are {count} number of rows.");

            // Address Information
            address.Street = Request.Form["inputStreet"];
            address.Barangay = Request.Form["inputBarangay"];
            address.City = Request.Form["inputCity"];
            address.Province = Request.Form["inputProvince"];
            address.ZipCode = Convert.ToInt32(Request.Form["inputZipCode"]);

            int newAddressID = new Retrieve().AddressID(con, address);

            if (count == 1)
            {
                if (newAddressID == -1)
                {
                    Console.WriteLine($"No new address is inserted, ID:  {oldAddressID}");
                    Console.WriteLine(
                        $"UPDATE STUDENT SET GuardianID = {newAddressID} WHERE StudentID = {student.StudentID};");
                    new Update().ExistingAddress(con, address, oldAddressID);
                    //new Update().ExistingGuardian(con, guardian, oldGuardianID);
                    Console.WriteLine("Updating address information (if)");
                }
                else
                {
                    Console.WriteLine($"An existing address is used, ID:  {newAddressID}");
                    Console.WriteLine(
                        $"UPDATE STUDENT SET AddressID = {newAddressID} WHERE StudentID = {student.StudentID} AND AddressID = {oldAddressID};");
                    new Update().Address(con, address, student.StudentID, newAddressID);
                }
            }
            else if (count > 1)
            {
                Console.WriteLine("The address count is " + count);
                new Insert().Address(con, address);
                newAddressID = new Retrieve().AddressID(con, address);
                Console.WriteLine($"A new address is inserted, ID:  {newAddressID}");
                Console.WriteLine(
                    $"UPDATE STUDENT SET AddressID = {newAddressID} WHERE StudentID = {student.StudentID} AND AddressID = {oldAddressID};");
                new Update().Address(con, address, student.StudentID, newAddressID);
                Console.WriteLine("Updating address information (else if)");
            }
        }

        return RedirectToPage("./ModifyPersonalInformation");
    }

    public async Task<IActionResult> OnPostSaveStudentInformationAsync()
    {
        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            con.Open();
            student.StudentID = Convert.ToInt64(TempData["StudentID"].ToString());

            student.FirstName = Request.Form["inputFirstName"];
            student.MiddleName = Request.Form["inputMiddleName"];
            student.LastName = Request.Form["inputLastName"];
            student.Gender = Request.Form["inputGender"];
            student.Status = Request.Form["inputStatus"];
            student.Citizenship = Request.Form["inputCitizenship"];
            student.Birthday = Request.Form["inputBirthday"];
            student.Birthplace = Request.Form["inputBirthplace"];
            student.Religion = Request.Form["inputReligion"];

            new Update().Student(con, student);
        }

        return RedirectToPage("./ModifyPersonalInformation");
    }


    public void InitializeStudentInformation()
    {
        const string query = "SELECT * FROM STUDENT WHERE StudentID = @StudentID";

        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@StudentID", student.StudentID);
                try
                {
                    con.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                ViewPersonalInformationModel personalInformationItem = new ViewPersonalInformationModel
                                {
                                    StudentID = Convert.ToInt32(reader["StudentID"].ToString()),
                                    FirstName = reader["FirstName"].ToString(),
                                    MiddleName = reader["MiddleName"].ToString(),
                                    LastName = reader["LastName"].ToString(),
                                    Gender = reader["Gender"].ToString(),
                                    Status = reader["Status"].ToString(),
                                    Citizenship = reader["Citizenship"].ToString(),
                                    Birthday = ((DateTime)reader["Birthday"]).ToString("yyyy-MM-dd"),
                                    Birthplace = reader["Birthplace"].ToString(),
                                    Religion = reader["Religion"].ToString(),
                                };
                                StudentInformation.Add(personalInformationItem);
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

    public void InitializeGuardianInformation()
    {
        const string query =
            "SELECT GUARDIAN.FirstName, GUARDIAN.MiddleName, GUARDIAN.LastName, GUARDIAN.Relationship, GUARDIAN.Birthday, GUARDIAN.Religion, GUARDIAN.Phone, GUARDIAN.Email FROM GUARDIAN RIGHT JOIN STUDENT ON STUDENT.GuardianID = GUARDIAN.GuardianID WHERE StudentID = @StudentID;";

        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@StudentID", student.StudentID);
                try
                {
                    con.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                ViewPersonalInformationModel guardianInformationItem = new ViewPersonalInformationModel
                                {
                                    GuardianFirstName = reader["FirstName"].ToString(),
                                    GuardianMiddleName = reader["MiddleName"].ToString(),
                                    GuardianLastName = reader["LastName"].ToString(),
                                    GuardianRelationship = reader["Relationship"].ToString(),
                                    GuardianReligion = reader["Religion"].ToString(),
                                    GuardianBirthday = ((DateTime)reader["Birthday"]).ToString("yyyy-MM-dd"),
                                    GuardianPhone = Convert.ToInt64(reader["Phone"].ToString()),
                                    GuardianEmail = reader["Email"].ToString(),
                                };
                                GuardianInformation.Add(guardianInformationItem);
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

    public void InitializeAddressInformation()
    {
        const string query =
            "SELECT ADDRESS.Street, ADDRESS.Barangay, ADDRESS.City, ADDRESS.Province, ADDRESS.ZipCode FROM ADDRESS RIGHT JOIN STUDENT ON STUDENT.AddressID = ADDRESS.AddressID WHERE StudentID = @StudentID;";

        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@StudentID", student.StudentID);
                try
                {
                    con.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                ViewPersonalInformationModel addressInformationItem = new ViewPersonalInformationModel
                                {
                                    Street = reader["Street"].ToString(),
                                    Barangay = reader["Barangay"].ToString(),
                                    City = reader["City"].ToString(),
                                    Province = reader["Province"].ToString(),
                                    ZipCode = Convert.ToInt32(reader["ZipCode"].ToString()),
                                };
                                AddressInformation.Add(addressInformationItem);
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

    public async Task<IActionResult> OnPostCompliedSchoolForm10Async()
    {
        int selectedRadio = Convert.ToInt32(Request.Form["compliedSchoolForm10"]);
        Console.WriteLine(selectedRadio);
        string query = $"UPDATE REGISTRATION SET SchoolForm10 = {selectedRadio} WHERE RegistrationID=@RegistrationID;";
        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            student.StudentID = Convert.ToInt64(TempData["StudentID"].ToString());
            registration.YearLevel = TempData["YearLevel"].ToString();
            registration.SchoolYear = TempData["SchoolYear"].ToString();
            TempData.Keep();
            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                con.Open();
                int registrationID = new Retrieve().RegistrationID
                (
                    con,
                    student.StudentID,
                    registration.YearLevel,
                    registration.SchoolYear);
                Console.WriteLine("Registration ID for SF10: " + registrationID);
                cmd.Parameters.AddWithValue("@RegistrationID", registrationID);
                try
                {
                    int affectedRows = cmd.ExecuteNonQuery();
                    if (affectedRows > 0)
                    {
                        Console.WriteLine("School Form 10 updated successfully.");
                    }
                    else
                    {
                        Console.WriteLine("School Form 10 update failed.");
                    }
                }
               catch (Exception ex)
                {
                    Console.WriteLine("School Form 10 update failed.");
                    Console.WriteLine(ex.Message);
                }
            }
        }
        return RedirectToPage("./ModifyPersonalInformation");
    }
    
    public async Task<IActionResult> OnPostCompliedReportCardAsync()
    {
        int selectedRadio = Convert.ToInt32(Request.Form["compliedReportCard"]);
        string query = $"UPDATE REGISTRATION SET ReportCard = '{selectedRadio}' WHERE RegistrationID=@RegistrationID;";
        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            student.StudentID = Convert.ToInt64(TempData["StudentID"].ToString());
            registration.YearLevel = TempData["YearLevel"].ToString();
            registration.SchoolYear = TempData["SchoolYear"].ToString();
            TempData.Keep();
            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                con.Open();
                int registrationID = new Retrieve().RegistrationID
                (
                    con,
                    student.StudentID,
                    registration.YearLevel,
                    registration.SchoolYear);
                Console.WriteLine("Registration ID for SF10: " + registrationID);
                cmd.Parameters.AddWithValue("@RegistrationID", registrationID);
                try
                {
                    int affectedRows = cmd.ExecuteNonQuery();
                    if (affectedRows > 0)
                    {
                        Console.WriteLine("School Form 10 updated successfully.");
                    }
                    else
                    {
                        Console.WriteLine("School Form 10 update failed.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("School Form 10 update failed.");
                    Console.WriteLine(ex.Message);
                }
            }
        }
        return RedirectToPage("./ModifyPersonalInformation");
    }
    public async Task<IActionResult> OnPostCompliedBirthCertificateAsync()
    {
        int selectedRadio = Convert.ToInt32(Request.Form["compliedBirthCertificate"]);
        string query = $"UPDATE REGISTRATION SET BirthCertificate = '{selectedRadio}' WHERE RegistrationID=@RegistrationID;";
        
        using (MySqlConnection con = new MySqlConnection(Database.ConnectionString))
        {
            student.StudentID = Convert.ToInt64(TempData["StudentID"].ToString());
            registration.YearLevel = TempData["YearLevel"].ToString();
            registration.SchoolYear = TempData["SchoolYear"].ToString();
            TempData.Keep();
            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                con.Open();
                int registrationID = new Retrieve().RegistrationID
                (
                    con,
                    student.StudentID,
                    registration.YearLevel,
                    registration.SchoolYear);
                Console.WriteLine("Registration ID for SF10: " + registrationID);
                cmd.Parameters.AddWithValue("@RegistrationID", registrationID);
                try
                {
                    int affectedRows = cmd.ExecuteNonQuery();
                    if (affectedRows > 0)
                    {
                        Console.WriteLine("Birth Certificate updated successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Birth Certificate update failed.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("School Form 10 update failed.");
                    Console.WriteLine(ex.Message);
                }
            }
        }
        return RedirectToPage("./ModifyPersonalInformation");
    }
}