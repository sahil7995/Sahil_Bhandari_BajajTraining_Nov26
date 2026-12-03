using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PO.Models;

public class Customer : Person
{
    [Key]
    public int CustomerId { get; set; }

    [JsonIgnore]
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}

