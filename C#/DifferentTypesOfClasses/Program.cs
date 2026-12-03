using BajajMath;

namespace DifferentTypesOfClasses
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Class types along with Inheritance");

            Parent parent = new Parent();


            //AdvancedMath advancedMath = new AdvancedMath();
            //advancedMath.Addition(1, 2);
            //Order o1=new Order();
            //Console.WriteLine(o1.GetOrderID());
            //Order o2=new Order();
            //Console.WriteLine(o2.GetOrderID());
            //Order o3= new Order();
            //Console.WriteLine(o3.GetOrderID());


          //  var i = 100; //var valur shoud be initialised at the time of declaration,compiler will make a decision to assign appropriate type , type cannot be changed further
            Customer customer = new Customer()  // object intitialzer(giving all the params value at the time of oject creation)
            {
                CustomerId = 1,
                SocialId = 50,
                FullName = "John doe",
                Address = " fdfkdgj kgj kdgj ",

            };
            Order order = new Order()
            {
                OrderDate = DateTime.Now,
                OrderId = 4545,
                RequiredDate = DateTime.Now.Date.AddDays(1),
                CustomerId = customer.CustomerId

            };

            var CustomerOrder = new //anonymous type
            {
                CustId = customer.CustomerId,
                ContactName = customer.FullName,
                ContactNumber = customer.Phone,
                OId = order.OrderId,
                DeliveryDate = order.RequiredDate

            };

            Console.WriteLine($"you need to deliver an order to {CustomerOrder.ContactName} whose contact number is {CustomerOrder.ContactNumber}");
        }
        //class Order
        //{
        //    public Order() 
        //    {
        //        Counter.IncrementCounter();
        //    }
        //    public int GetOrderID()
        //    {
        //        return Counter.Count;
        //    }
        //}
    }
}
