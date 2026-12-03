using System.ComponentModel.DataAnnotations;

namespace FirstMVCApp.Models;

public class Category
{
    public int CategoryId { get; set; }


    [Required(ErrorMessage = "Category Name is required")]
    [MinLength(4, ErrorMessage = "Category Name should be minimum 4 characters")]
    [MaxLength(50, ErrorMessage = "Category Name should be maximum 50 characters")]
    public string  CategoryName { get; set; }=string.Empty;


    [Required(ErrorMessage = "Category Description is required")]
    [MaxLength(200, ErrorMessage = "Category Description should be maximum 200 characters")]
    public string Description { get; set; }=string.Empty;
}
