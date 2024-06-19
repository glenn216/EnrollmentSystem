namespace EnrollmentSystem;

public struct Query
{
    public struct Insert
    {
        public const string ADDRESS =
            "INSERT INTO `ADDRESS` (Street, Barangay, City, Province, ZipCode) " +
            "VALUES (@Street, @Barangay, @City, @Province, @ZipCode);";
        
        public const string GUARDIAN =
            "INSERT INTO `GUARDIAN` (UserTypeID, FirstName, MiddleName, LastName, Relationship, Birthday, Religion, Phone, Email) " +
            "VALUES (@UserTypeID, @FirstName, @MiddleName, @LastName, @Relationship, @Birthday, @Religion, @Phone, @Email);";
        
        public const string STUDENT =
            "INSERT INTO `STUDENT` (AddressID, GuardianID, UserTypeID, FirstName, MiddleName, LastName, Gender, Status, Citizenship, Birthday, Birthplace, Religion) " +
            "VALUES (@AddressID, @GuardianID, @UserTypeID, @FirstName, @MiddleName, @LastName, @Gender, @Status, @Citizenship, @Birthday, @Birthplace, @Religion);";
    }

    public struct Retrieve
    {
        // retrieve StudentID
        public const string STUDENT_ID =
            "SELECT StudentID FROM `STUDENT` WHERE FirstName=@FirstName AND MiddleName=@MiddleName AND LastName=@LastName AND Gender=@Gender AND Status=@Status AND Citizenship=@Citizenship AND Birthday=@Birthday AND Birthplace=@Birthplace AND Religion=@Religion;";
        
        // retrieve GuardianID
        public const string GUARDIAN_ID =
            "SELECT GuardianID FROM `GUARDIAN` WHERE FirstName=@GuardianFirstName AND MiddleName=@GuardianMiddleName AND LastName=@GuardianLastName AND Relationship=@GuardianRelationship AND Birthday=@GuardianBirthday AND Religion=@GuardianReligion AND Phone=@GuardianPhone AND Email=@GuardianEmail;";
        
        // retrieve AddressID
        public const string ADDRESS_ID =
            "SELECT AddressID FROM `ADDRESS` WHERE Street=@Street AND Barangay=@Barangay AND City=@City AND Province=@Province AND ZipCode=@ZipCode;";
        
        // retrieve RegistrationID
        public const string REGISTRATION_ID =
            "SELECT REGISTRATION.RegistrationID FROM REGISTRATION INNER JOIN LEVEL ON REGISTRATION.LevelID = LEVEL.LevelID WHERE StudentID = @StudentID AND LEVEL.Level = @Level AND REGISTRATION.Year = @Year;";

        public const string GUARDIAN_ID_FROM_STUDENT = 
            "SELECT GuardianID FROM STUDENT WHERE StudentID = @StudentID";
        public const string ADDRESS_ID_FROM_STUDENT = 
            "SELECT AddressID FROM STUDENT WHERE StudentID = @StudentID";

    }

    public struct Count
    {
        public const string GUARDIAN_ID = "SELECT COUNT(*) FROM STUDENT WHERE GuardianID = @GuardianID;";
        public const string ADDRESS_ID = "SELECT COUNT(*) FROM STUDENT WHERE AddressID = @AddressID;";
        public const string GUARDIAN_ACCOUNT_ID = "SELECT COUNT(*) FROM ACCOUNT WHERE GuardianID = @GuardianID;";
    }

    public struct Update
    {
        public const string GUARDIAN = "UPDATE STUDENT " +
                                       "SET " +
                                       "GuardianID = @GuardianID " +
                                       "WHERE " +
                                       "StudentID = @StudentID;";
        public const string EXISTING_GUARDIAN = "UPDATE GUARDIAN " +
                                       "SET " +
                                       "FirstName = @FirstName, " +
                                       "MiddleName = @MiddleName, " +
                                       "LastName = @LastName, " +
                                       "Relationship = @Relationship, " +
                                       "Birthday = @Birthday, " +
                                       "Religion = @Religion, " +
                                       "Phone = @Phone, " +
                                       "Email = @Email " +
                                       "WHERE " +
                                       "GuardianID = @GuardianID;";
        
        public const string ADDRESS = "UPDATE STUDENT " +
                                       "SET " +
                                       "AddressID = @AddressID " +
                                       "WHERE " +
                                       "StudentID = @StudentID;";
        
        public const string EXISTING_ADDRESS = "UPDATE ADDRESS " +
                                                "SET " +
                                                "Street = @Street, " +
                                                "Barangay = @Barangay, " +
                                                "City = @City, " +
                                                "Province = @Province, " +
                                                "ZipCode = @ZipCode " +
                                                "WHERE " +
                                                "AddressID = @AddressID;";
        
        public const string GRADE_LEVEL_AND_SCHOOLYEAR = "UPDATE REGISTRATION " +
                                       "SET " +
                                       "LevelID = @LevelID, " +
                                       "Year = @SchoolYear " +
                                       "WHERE " +
                                       "RegistrationID = @RegistrationID;";
        
        public const string STUDENT =  "UPDATE STUDENT " +
                                       "SET " +
                                       "FirstName = @FirstName, " +
                                       "MiddleName = @MiddleName, " +
                                       "LastName = @LastName, " +
                                       "Gender = @Gender, " +
                                       "Status = @Status, " +
                                       "Citizenship = @Citizenship, " +
                                       "Birthday = @Birthday, " +
                                       "Birthplace = @Birthplace, " +
                                       "Religion = @Religion " +
                                       "WHERE " +
                                       "StudentID = @StudentID;";
    }
    
}