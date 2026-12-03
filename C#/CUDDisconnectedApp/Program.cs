using Microsoft.Data.SqlClient;
using System.Data;

namespace CUDDisconnectedApp;

internal class Program
{
    static void Main(string[] args)
    {
        string connectionString = "Server=LAPTOP-01CAJ9DT\\SQLEXPRESS;Database=AdoDotNetDb;Integrated Security=true;TrustServerCertificate=true";
        using (SqlConnection CN = new SqlConnection(connectionString))
        {
            using (SqlDataAdapter DA = new SqlDataAdapter("select * from Customers", CN))
            {

                SqlCommandBuilder CB = new SqlCommandBuilder(DA);// for writing insert, update and delete commands for the data adapter

                DataSet DS = new DataSet();
                DA.Fill(DS, "DtCustomers");

                foreach (DataRow row in DS.Tables[0].Rows)
                {
                    Console.WriteLine($"customer id is {row[0]} contact name is {row[1]} and city is {row[2]}");
                }

                //Console.WriteLine("Inserting new row in data table");
                //DataRow newRow = DS.Tables[0].NewRow();
                //newRow[0] = 1001;
                //newRow[1] = "John Doe";
                //newRow[2] = "New York";
                //DS.Tables[0].Rows.Add(newRow);

                //DA.Update(DS.Tables[0]); // Update the database with the changes made in the DataSet

                //Console.WriteLine("updating existing row in data table");
                //DataRow existingRow = DS.Tables[0].Rows[5];
                //existingRow[1] = "Jane Doe";
                //existingRow[2] = "Los Angeles";

                //DA.Update(DS.Tables[0]); // Update the database with the changes made in the DataSet

                Console.WriteLine("Deleting existing row in data table");
                DS.Tables[0].Rows[5].Delete();
                DA.Update(DS.Tables[0]); // Update the database with the changes made in the DataSet
            }
        }

    }
}
