using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Primitives;

namespace EnrollmentSystem.Pages;

public class PersonalInformationModel : PageModel
{
    [BindProperty] public string Course { get; set; }


    [BindProperty] public string YearLevel { get; set; }


    [BindProperty] public string EnrollmentClassification { get; set; }


    [BindProperty] public string SchoolYear { get; set; }


    [BindProperty] public string Term { get; set; }


    [BindProperty] public string FirstName { get; set; }


    [BindProperty] public string MiddleName { get; set; }


    [BindProperty] public string LastName { get; set; }


    [BindProperty] public string Gender { get; set; }


    [BindProperty] public string Status { get; set; }


    [BindProperty] public string Citizenship { get; set; }


    [BindProperty, DisplayFormat(DataFormatString = "{0:MM-dd-yyyy}", ApplyFormatInEditMode = true)]

public string Birthday { get; set; }

    [BindProperty] public string Birthplace { get; set; }


    [BindProperty] public string Religion { get; set; }


    [BindProperty] public string Street { get; set; }


    [BindProperty] public string Barangay { get; set; }


    [BindProperty] public string City { get; set; }


    [BindProperty] public string Province { get; set; }


    [BindProperty] public string ZipCode { get; set; }

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        //PERSONAL INFORMATION
        //   - Program Enrollment Information
        Course = Request.Form["inputCourse"];
        YearLevel = Request.Form["inputYearLevel"];
        // EnrollmentClassification = Request.Form["input"];
        SchoolYear = Request.Form["inputSchoolYear"];
        Term = Request.Form["inputTerm"];
        
        //   - Student's Information
        FirstName = Request.Form["inputFirstName"];
        MiddleName = Request.Form["inputMiddleName"];
        LastName = Request.Form["inputCourse"];
        Gender = Request.Form["inputGender"];
        Status = Request.Form["inputStatus"];
        Citizenship = Request.Form["inputCitizenship"];
        Birthday = Request.Form["inputBirthday"];
        Birthplace = Request.Form["inputBirthplace"];
        Religion = Request.Form["inputReligion"];
        
        //   - Address
        Street = Request.Form["inputStreet"];
        Barangay = Request.Form["inputBarangay"];
        City = Request.Form["inputCity"];
        Province = Request.Form["inputProvince"];
        ZipCode = Request.Form["inputZipCode"];
        var course = Course;
        var yearLevel = YearLevel;
        var enrollmentClassification = EnrollmentClassification;
        var schoolYear = SchoolYear;
        var term = Term;
        var firstName = FirstName;
        var middleName = MiddleName;
        var lastName = LastName;
        var gender = Gender;
        var status = Status;
        var citizenship = Citizenship;
        var birthday = Birthday;
        var birthplace = Birthplace;
        var religion = Religion;
        var street = Street;
        var barangay = Barangay;
        var city = City;
        var province = Province;
        var zipCode = ZipCode;
        
        /* i-change lang ni kung ready na ang next page */
        return RedirectToPage("Success"); 
    }
}