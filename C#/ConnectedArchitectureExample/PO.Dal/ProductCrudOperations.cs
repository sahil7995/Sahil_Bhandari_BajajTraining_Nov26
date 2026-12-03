using Microsoft.Data.SqlClient;
using PO.Models;
using System.Data;

namespace PO.Dal;

public class ProductCrudOperations
{
    private readonly string _connectionString = "Server=LAPTOP-01CAJ9DT\\SQLEXPRESS;Database=AdoDotNetDb;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

    public List<Product> GetAllProducts()
    {
        List<Product> products = new List<Product>();
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();
            using (SqlCommand CMD = new SqlCommand("sp_GetAllProducts", CN))
            {
                CMD.CommandType = CommandType.StoredProcedure;
                using (SqlDataReader DR = CMD.ExecuteReader())
                {
                    while (DR.Read())
                    {
                        products.Add(new Product
                        {
                            ProductID = Convert.ToInt32(DR[0]),
                            ProductName = Convert.ToString(DR[1]) ?? string.Empty,
                            CategoryID = Convert.ToInt32(DR[2]),
                            UnitPrice = Convert.ToDecimal(DR[3]),
                            UnitsInStock = Convert.ToInt32(DR[4])
                        });
                    }
                }
            }
        }
        return products;
    }

    public int InsertProduct(Product product)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();
            using (SqlCommand CMD = new SqlCommand("sp_InsertProduct", CN))
            {
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.Parameters.AddWithValue("@ProductName", product.ProductName);
                CMD.Parameters.AddWithValue("@CategoryID", product.CategoryID);
                CMD.Parameters.AddWithValue("@UnitPrice", product.UnitPrice);
                CMD.Parameters.AddWithValue("@UnitsInStock", product.UnitsInStock);
                return CMD.ExecuteNonQuery() > 0 ? 1 : 0;
            }
        }
    }
}