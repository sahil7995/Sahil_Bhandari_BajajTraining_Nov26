using Microsoft.Data.SqlClient;
using System.Data;

namespace CRUDOperationsDisconnected;

internal class Program
{
    static void Main(string[] args)
    {
        string connectionString = "Server=LAPTOP-01CAJ9DT\\SQLEXPRESS;Database=AdoDotNetDb;Integrated Security=true;TrustServerCertificate=true";

        using (SqlConnection cn = new SqlConnection(connectionString))
        {
            // 1. Setup DataAdapters for Categories, Products, and Employees
            SqlDataAdapter daCategories = new SqlDataAdapter("SELECT * FROM Categories", cn);
            SqlDataAdapter daProducts = new SqlDataAdapter("SELECT * FROM Products", cn);
            SqlDataAdapter daEmployees = new SqlDataAdapter("SELECT * FROM Employees", cn);

            // 2. CRITICAL FIX: Fetch primary key metadata into the DataTables 
            // This prevents DBConcurrencyException by allowing proper primary key tracking.
            daCategories.MissingSchemaAction = MissingSchemaAction.AddWithKey;
            daProducts.MissingSchemaAction = MissingSchemaAction.AddWithKey;
            daEmployees.MissingSchemaAction = MissingSchemaAction.AddWithKey;

            // 3. CommandBuilders to automatically generate SQL statements for DA updates
            SqlCommandBuilder cbCategories = new SqlCommandBuilder(daCategories);
            SqlCommandBuilder cbProducts = new SqlCommandBuilder(daProducts);
            SqlCommandBuilder cbEmployees = new SqlCommandBuilder(daEmployees);

            // 4. Fill DataSet
            DataSet ds = new DataSet();
            daCategories.Fill(ds, "Categories");
            daProducts.Fill(ds, "Products");
            daEmployees.Fill(ds, "Employees");

            // 5. Establish In-Memory Relationship (Categories -> Products)
            DataRelation catProdRelation = new DataRelation(
                "FK_Categories_Products",
                ds.Tables["Categories"].Columns["CategoryID"],
                ds.Tables["Products"].Columns["CategoryID"]
            );
            ds.Relations.Add(catProdRelation);

            //Read
            Console.WriteLine("=== READING DATA & RELATIONSHIPS ===");
            foreach (DataRow catRow in ds.Tables["Categories"].Rows)
            {
                Console.WriteLine($"\nCategory: {catRow["CategoryName"]}");

                DataRow[] childProducts = catRow.GetChildRows(catProdRelation);
                foreach (DataRow prod in childProducts)
                {
                    Console.WriteLine($"   Product: {prod["ProductName"]} | Price: {prod["UnitPrice"]}");
                }
            }

            //Create
            Console.WriteLine("\n=== INSERTING NEW RECORD ===");
            DataRow newEmployee = ds.Tables["Employees"].NewRow();
            newEmployee["FirstName"] = "Alice";
            newEmployee["LastName"] = "Smith";
            newEmployee["Title"] = "Developer";
            newEmployee["BirthDate"] = new DateTime(1995, 5, 12);

            ds.Tables["Employees"].Rows.Add(newEmployee);
            daEmployees.Update(ds, "Employees"); // Push insert to database
            Console.WriteLine("New employee inserted successfully.");

            //update
            if (ds.Tables["Products"].Rows.Count > 0)
            {
                Console.WriteLine("\n=== UPDATING RECORD ===");
                DataRow targetProduct = ds.Tables["Products"].Rows[0];
                targetProduct["UnitPrice"] = Convert.ToDecimal(targetProduct["UnitPrice"]) + 10.00m;

                daProducts.Update(ds, "Products"); // Push update to database
                Console.WriteLine("Product price updated successfully.");
            }

            //delete
            if (ds.Tables["Employees"].Rows.Count > 0)
            {
                Console.WriteLine("\n=== DELETING RECORD ===");
                // Target the last row safely
                int lastRowIndex = ds.Tables["Employees"].Rows.Count - 1;
                DataRow targetEmployee = ds.Tables["Employees"].Rows[lastRowIndex];

                targetEmployee.Delete(); // Marks row for deletion in DataSet
                daEmployees.Update(ds, "Employees"); // Push delete to database safely
                Console.WriteLine("Employee deleted successfully.");
            }
        }
    }
}
