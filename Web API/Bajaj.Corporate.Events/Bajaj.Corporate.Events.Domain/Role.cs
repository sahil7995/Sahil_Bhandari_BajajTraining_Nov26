using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain;

public class Role
{
    [Key]
    public int RoleId { get; set; }
    [Required(ErrorMessage="Role Name is required field")]
    [MaxLength(50,ErrorMessage ="Role Name should not be more than 50 chararcter")]
    public string RoleName { get; set; } = string.Empty;
    [Required(ErrorMessage = "Role Description is required field")]
    [MaxLength(200, ErrorMessage = "Role Description should not be more than 200 chararcter")]
    public string Description { get; set; } = string.Empty;

    public ICollection<User>? Users { get; set; }

}
