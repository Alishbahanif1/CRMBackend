using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

public class CreateCustomerDto
{
    [Required]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces.")]
    public string Name { get; set; }

    [Required]
    [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.com$", ErrorMessage = "Email must be valid and end with .com")]
    public string Email { get; set; }

    [Required]
    [RegularExpression(@"^\d+$", ErrorMessage = "Phone number must contain digits only.")]
    [StringLength(15, MinimumLength = 11, ErrorMessage = "Phone number must be at least 11 digits.")]
    public string Phone { get; set; }
}
