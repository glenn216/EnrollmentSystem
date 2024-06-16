namespace EnrollmentSystem;

public struct _Guardian
{
    // Guardian's Information
    public int GuardianID { get; set; }
    public string FirstName { get; set; }
    public string MiddleName { get; set; }
    public string LastName { get; set; }
    public string Relationship { get; set; }
    public string Birthday { get; set; }
    public string Religion { get; set; }
    //Guardian's Contact Information
    public long Phone { get; set; }
    public string Email { get; set; }
}