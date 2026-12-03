using Microsoft.Data.SqlClient;
using PO.Models;
using System.Data;

namespace PO.Dal;

public class CategoryCrudOperations
{
    private readonly string _connectionString = "Server=LAPTOP-01CAJ9DT\\SQLEXPRESS;Database=AdoDotNetDb;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

    public List<Category> GetAllCategories()
    {
        List<Category> categories = new List<Category>();
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();
            using (SqlCommand CMD = new SqlCommand("sp_GetAllCategories", CN))
            {
                CMD.CommandType = CommandType.StoredProcedure;
                using (SqlDataReader DR = CMD.ExecuteReader())
                {
                    while (DR.Read())
                    {
                        categories.Add(new Category
                        {
                            CategoryID = Convert.ToInt32(DR[0]),
                            CategoryName = Convert.ToString(DR[1]) ?? string.Empty,
                            Description = Convert.ToString(DR[2]) ?? string.Empty
                        });
                    }
                }
            }
        }
        return categories;
    }

    public int InsertCategory(Category category)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();
            using (SqlCommand CMD = new SqlCommand("sp_InsertCategory", CN))
            {
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.Parameters.AddWithValue("@CategoryName", category.CategoryName);
                CMD.Parameters.AddWithValue("@Description", category.Description);
                return CMD.ExecuteNonQuery() > 0 ? 1 : 0;
            }
        }
    }
}