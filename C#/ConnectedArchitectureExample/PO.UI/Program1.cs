using PO.Models;
using PO.Dal;

namespace PO.UI;

internal class Program1
{
    static void Main(string[] args)
    {
        EmployeeCrudOperations empDal = new EmployeeCrudOperations();
        CategoryCrudOperations catDal = new CategoryCrudOperations();
        ProductCrudOperations prodDal = new ProductCrudOperations();

        // 1. Test Read All Employees
        Console.WriteLine("=== ALL EMPLOYEES ===");
        var employees = empDal.GetAllEmployees();
        foreach (var emp in employees)
        {
            Console.WriteLine($"ID: {emp.EmployeeID}, Name: {emp.FirstName} {emp.LastName}, Title: {emp.Title}");
        }

        // 2. Test Get Single Employee Details
        Console.WriteLine("\n=== EMPLOYEE DETAILS (ID: 1) ===");
        var singleEmp = empDal.GetEmployeeDetails(1);
        if (singleEmp != null)
        {
            Console.WriteLine($"{singleEmp.FirstName} {singleEmp.LastName} - {singleEmp.Title}");
        }

        // 3. Test Read Categories & Products (Relational display)
        Console.WriteLine("\n=== CATEGORIES & PRODUCTS ===");
        var categories = catDal.GetAllCategories();
        var products = prodDal.GetAllProducts();

        foreach (var cat in categories)
        {
            Console.WriteLine($"\nCategory: {cat.CategoryName}");
            var catProducts = products.Where(p => p.CategoryID == cat.CategoryID);
            foreach (var prod in catProducts)
            {
                Console.WriteLine($"   -> Product: {prod.ProductName} (${prod.UnitPrice})");
            }
        }

        /* 
        // 4. Test Insert Employee Example
        Employee newEmp = new Employee() {
            FirstName = "Sarah",
            LastName = "Connor",
            Title = "Security Lead",
            BirthDate = new DateTime(1984, 5, 12)
        };
        if (empDal.InsertEmployee(newEmp) > 0)
            Console.WriteLine("\nEmployee inserted successfully via connected architecture!");
        */
    }
}
