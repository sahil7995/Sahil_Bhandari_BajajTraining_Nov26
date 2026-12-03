using System.ComponentModel.DataAnnotations;
namespace PO.Entities;

public class Customer : Person
{
    [Key]   //makes the property as P.K in our database
    public int CustomerId { get; set; } //Id and entity name with Id(CustomerId) automatically becomes P.K in our database
   
   // [NotMapped]  //is to be excluded to be converted to a column in our database
    public DateTime JoiningDate { get; set; }
    public bool IsActive { get; set; }

    public ICollection<Order>? Orders { get; set; }
}
