using System.Xml.Linq;

namespace ProblemStatement;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("find total no. of customers in each city ?");

        //    Dictionary<string, int> dict = new Dictionary<string, int>();
        //foreach (var item in GetAllCustomers())
        //{
        //    if (dict.ContainsKey(item.City))
        //    {
        //        dict[item.City]++;
        //    }
        //    else
        //    {
        //        dict[item.City] = 1;
        //    }
        //}

        //foreach (var i in dict)
        //{
        //    Console.WriteLine($"City: {i.Key}, Total Customers: {i.Value}");
        //}

        //var finalResult = from customer in GetAllCustomers()
        //                  group customer by customer.City into customerGroup
        //                  select new
        //                  {
        //                      City = customerGroup.Key,
        //                      TotalCustomers = customerGroup.Count()
        //                  };
        //foreach (var item in finalResult)
        //{
        //    Console.WriteLine($"In city {item.City}, there are {item.TotalCustomers} customers.");
        //}
        var finalResult = GetAllCustomers()
    .GroupBy(customer => customer.City)
    .Select(customerGroup => new
    {
        City = customerGroup.Key,
        TotalCustomers = customerGroup.Count()
    });



        //var allCustomers = from customer in GetAllCustomers()
        //                   select customer;

        //foreach (var item in allCustomers)
        //{
        //    Console.WriteLine($"Customer ID {item.CustomerId}, Name: {item.ContactName}, City: {item.City}");
        //}
        //Console.WriteLine();
        // Calling .Select(c => c) is redundant in method syntax; GetAllCustomers() already returns the collection.
        var allCustomers = GetAllCustomers().Select(customer => customer);
        // Or simply:
        var allCustomers = GetAllCustomers();



        //var query2 = from order in GetAllOrders()
        //             select order;
        //foreach (var item in query2)
        //{
        //    Console.WriteLine($"Order ID: {item.OrderId}, Order Date: {item.OrderDate}, Required Date: {item.RequiredDate}, Customer ID: {item.CustomerId}");
        //}
        //Console.WriteLine();
        // Similarly, .Select(o => o) is optional when no projection/transformation is needed.
        var query2 = GetAllOrders().Select(order => order);
        // Or simply:
        var query2 = GetAllOrders();



        //var query3 = from customer in GetAllCustomers()
        //             join
        //             order in GetAllOrders()
        //               on customer.CustomerId equals order.CustomerId
        //               join
        //               orderItem in GetAllOrderItems()
        //               on order.OrderId equals orderItem.OrderId
        //               join     
        //               Product in GetAllProducts()
        //               on orderItem.ProductId equals Product.ProductId
        //             select new
        //             {
        //                 CustomerName=customer.ContactName,
        //                 ShipCity=customer.City,
        //                 OrderDate = order.OrderDate,
        //                 ShipDate = order.RequiredDate,
        //                 ProductName= Product.ProductName,
        //                 ActualPrice=Product.Price,
        //                 SellingPrice= Product.Price - (Product.Price * Product.Discount / 100),
        //                 PayableAmount= Product.Price - (Product.Price * Product.Discount / 100) * orderItem.Quantity
        //             };
        //foreach (var item in query3)
        //{
        //    //Console.WriteLine($"Customer {item.CustomerName} from {item.ShipCity} has an order on {item.OrderDate} with a required ship date of {item.ShipDate}");
        //    Console.WriteLine($"Customer {item.CustomerName} from {item.ShipCity} has an order on {item.OrderDate} with a required ship date of {item.ShipDate} having product name {item.ProductName} with actual price {item.ActualPrice} and selling price {item.SellingPrice}  for a total of {item.PayableAmount}");
        //}
        //Console.WriteLine();
        var query3 = GetAllCustomers()
    .Join(
        GetAllOrders(),
        customer => customer.CustomerId,
        order => order.CustomerId,
        (customer, order) => new { customer, order }
    )
    .Join(
        GetAllOrderItems(),
        co => co.order.OrderId,
        orderItem => orderItem.OrderId,
        (co, orderItem) => new { co.customer, co.order, orderItem }
    )
    .Join(
        GetAllProducts(),
        coi => coi.orderItem.ProductId,
        product => product.ProductId,
        (coi, product) => new
        {
            CustomerName = coi.customer.ContactName,
            ShipCity = coi.customer.City,
            OrderDate = coi.order.OrderDate,
            ShipDate = coi.order.RequiredDate,
            ProductName = product.ProductName,
            ActualPrice = product.Price,
            SellingPrice = product.Price - (product.Price * product.Discount / 100),
            PayableAmount = product.Price - (product.Price * product.Discount / 100) * coi.orderItem.Quantity
        }
    );


        var query4=GetAllCustomers().Where(c=>c.CustomerId==1);
    }
        private static List<Order> GetAllOrders()
    {
        return new List<Order>
        {
            new Order()
            {
                OrderId=101,OrderDate=DateTime.Now,RequiredDate=DateTime.Now.AddDays(2),CustomerId=1
            },
            new Order()
            {
                OrderId=102,OrderDate=DateTime.Now,RequiredDate=DateTime.Now.AddDays(3),CustomerId=2
            },
            new     Order()
            {
                OrderId=103,OrderDate=DateTime.Now,RequiredDate=DateTime.Now.AddDays(4),CustomerId=3
            },
            new Order()
            {
                OrderId=104,OrderDate=DateTime.Now,RequiredDate=DateTime.Now.AddDays(5),CustomerId=4
            },
            new Order()
            {
                OrderId=105,OrderDate=DateTime.Now,RequiredDate=DateTime.Now.AddDays(6),CustomerId=5
            },
            new Order()
            {
                OrderId=106,OrderDate=DateTime.Now,RequiredDate=DateTime.Now.AddDays(7),CustomerId=1
            }
        };
    }
    private static List<Customer> GetAllCustomers()
    {
        return new List<Customer>
        {
            new Customer { CustomerId = 1, ContactName = "John Doe", City = "New York" },
            new Customer { CustomerId = 2, ContactName = "Jane Smith", City = "Los Angeles" },
            new Customer { CustomerId = 3, ContactName = "Michael Johnson", City = "Chicago" },
            new Customer { CustomerId = 4, ContactName = "Emily Davis", City = "New York" },
            new Customer { CustomerId = 5, ContactName = "William Brown", City = "Chicago" }
        };
    }
    private static List<Product> GetAllProducts()
    {
        var products = from xmlProduct in XElement.Load(@"C:\Users\SAHIL BHANDARI\OneDrive\Desktop\Bajaj Training\C#\ProblemAndAnswer\ProblemStatement\Products.xml").Elements()
                       select new Product
                       {
                           ProductId = Convert.ToInt32(xmlProduct.Attribute("ProductId").Value),
                           ProductName = xmlProduct.Attribute("ProductName").Value,
                           Price = Convert.ToDouble(xmlProduct.Attribute("Price").Value),
                           Discount=Convert.ToInt32(xmlProduct.Attribute("Discount").Value)
                       };
        return products.ToList();
    }
    private static List<OrderItem> GetAllOrderItems()
    {
        return new List<OrderItem>
        {
            new OrderItem { ItemID = 1, Quantity = 2, ProductId = 1001, OrderId = 101 },
            new OrderItem { ItemID = 2, Quantity = 1, ProductId = 1002, OrderId = 101 },
            new OrderItem { ItemID = 3, Quantity = 3, ProductId = 1003, OrderId = 102 },
            new OrderItem { ItemID = 4, Quantity = 2, ProductId = 1004, OrderId = 103 },
            new OrderItem { ItemID = 5, Quantity = 1, ProductId = 1005, OrderId = 104 }
        };
    }
}
