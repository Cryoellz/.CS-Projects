using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models;

public class Student
{
    public int StudentId { get; set; }

    [Required(ErrorMessage = "Full name is required.")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Course is required.")]
    public string Course { get; set; } = string.Empty;

    [Required(ErrorMessage = "Year level is required.")]
    [Range(1, 4, ErrorMessage = "Year level must be between 1 and 4.")]
    [Display(Name = "Year Level")]
    public int YearLevel { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;
}