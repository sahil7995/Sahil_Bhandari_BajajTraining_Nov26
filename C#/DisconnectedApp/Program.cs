using System.Data; // Dataset, DataTable, DataRow,datacolumn, DataRelation
using System.Net.ServerSentEvents;
using Microsoft.Data.SqlClient; // provider for microsoft sql server
namespace DisconnectedApp;

internal class Program
{
    static void Main(string[] args)
    {
        string connectionString = "Server=LAPTOP-01CAJ9DT\\SQLEXPRESS;Database=AdoDotNetDb;Integrated Security=true;TrustServerCertificate=true";
        using (SqlConnection CN = new SqlConnection(connectionString))
        {
            using (SqlDataAdapter DA = new SqlDataAdapter("select * from Customers", CN))
            {
                DataSet DS = new DataSet();
                DA.Fill(DS, "DtCustomers");

                foreach (DataRow row in DS.Tables[0].Rows) 
                {
                    Console.WriteLine($"customer id is {row[0]} contact name is {row[1]} and city is {row[2]}");
                }

            }
        }
        


    }
}

