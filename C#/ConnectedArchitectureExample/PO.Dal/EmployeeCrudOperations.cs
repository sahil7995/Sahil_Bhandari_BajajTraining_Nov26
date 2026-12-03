using Microsoft.Data.SqlClient;
using PO.Models;
using System.Data;

namespace PO.Dal;

public class EmployeeCrudOperations
{
    private readonly string _connectionString = "Server=LAPTOP-01CAJ9DT\\SQLEXPRESS;Database=AdoDotNetDb;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

    public List<Employee> GetAllEmployees()
    {
        List<Employee> employees = new List<Employee>();
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();
            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "sp_GetAllEmployees";
                using (SqlDataReader DR = CMD.ExecuteReader())
                {
                    while (DR.Read())
                    {
                        Employee emp = new Employee()
                        {
                            EmployeeID = Convert.ToInt32(DR[0]),
                            FirstName = Convert.ToString(DR[1]) ?? string.Empty,
                            LastName = Convert.ToString(DR[2]) ?? string.Empty,
                            Title = Convert.ToString(DR[3]) ?? string.Empty,
                            BirthDate = Convert.ToDateTime(DR[4])
                        };
                        employees.Add(emp);
                    }
                }
            }
        }
        return employees;
    }

    public Employee? GetEmployeeDetails(int employeeId)
    {
        Employee? employee = null;
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();
            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "sp_GetEmployeeById";
                CMD.Parameters.AddWithValue("@EmployeeID", employeeId);
                using (SqlDataReader DR = CMD.ExecuteReader())
                {
                    while (DR.Read())
                    {
                        employee = new Employee()
                        {
                            EmployeeID = Convert.ToInt32(DR[0]),
                            FirstName = Convert.ToString(DR[1]) ?? string.Empty,
                            LastName = Convert.ToString(DR[2]) ?? string.Empty,
                            Title = Convert.ToString(DR[3]) ?? string.Empty,
                            BirthDate = Convert.ToDateTime(DR[4])
                        };
                    }
                }
            }
        }
        return employee;
    }

    public int InsertEmployee(Employee employee)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();
            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "sp_InsertEmployee";
                CMD.Parameters.AddWithValue("@FirstName", employee.FirstName);
                CMD.Parameters.AddWithValue("@LastName", employee.LastName);
                CMD.Parameters.AddWithValue("@Title", employee.Title);
                CMD.Parameters.AddWithValue("@BirthDate", employee.BirthDate);

                int result = CMD.ExecuteNonQuery();
                return result > 0 ? 1 : 0;
            }
        }
    }

    public int UpdateEmployee(Employee employee)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();
            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "sp_UpdateEmployee";
                CMD.Parameters.AddWithValue("@EmployeeID", employee.EmployeeID);
                CMD.Parameters.AddWithValue("@FirstName", employee.FirstName);
                CMD.Parameters.AddWithValue("@LastName", employee.LastName);
                CMD.Parameters.AddWithValue("@Title", employee.Title);
                CMD.Parameters.AddWithValue("@BirthDate", employee.BirthDate);

                int result = CMD.ExecuteNonQuery();
                return result > 0 ? 1 : 0;
            }
        }
    }

    public int DeleteEmployee(int employeeId)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();
            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "sp_DeleteEmployee";
                CMD.Parameters.AddWithValue("@EmployeeID", employeeId);

                int result = CMD.ExecuteNonQuery();
                return result > 0 ? 1 : 0;
            }
        }
    }
}