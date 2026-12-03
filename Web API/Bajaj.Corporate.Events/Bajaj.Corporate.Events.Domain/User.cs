using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain;

public class User
{
    [Key]
    public int UserId { get; set; }
    [Required(ErrorMessage = "User Name is required field")]
    [MaxLength(100, ErrorMessage = "User Name should not be more than 100 chararcter")]
    [EmailAddress(ErrorMessage ="User Name should be valid Email Id")]
    public string UserName { get; set; } = string.Empty;
    [Required(ErrorMessage = "Password is required field")]
    [MaxLength(100, ErrorMessage = "Password should not be more than 100 chararcter")]
    public string Password { get; set; } = string.Empty;

    public int  RoleId { get; set; }
    public Role Role { get; set; } = new();

    public Employee? Employee { get; set; }
}
