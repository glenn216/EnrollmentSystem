namespace EnrollmentSystem;

public struct _Student
{
    public long StudentID { get; set; }
    public string FirstName { get; set; }
    public string MiddleName { get; set; }
    public string LastName { get; set; }
    public string Gender { get; set; }
    public string Status { get; set; }
    public string Citizenship { get; set; }
    public string Birthday { get; set; }
    public string Birthplace { get; set; }
    public string Religion { get; set; }
    public struct Classification
    {
        public const int Old = 1;
        public const int New = 2;
    }
}