namespace SimpleThreadExample;


internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine($"Main thread is running on thread {Thread.CurrentThread.ManagedThreadId}");
        Thread t1 = new Thread(() =>

        {
            for (int i = 0; i < 10; i++)
            {
                
            Console.WriteLine($"Job1 Value {i} is running on thread {Thread.CurrentThread.ManagedThreadId}");
            }

        });
        Thread t2=new Thread(Job2);
        
        t1.Priority = ThreadPriority.Highest;
        t2.Priority = ThreadPriority.Lowest;
        t1.Start();
        t2.Start();
        t1.Join();
        t2.Join();
        Console.WriteLine("Main thread finished");

    }
    private static void Job2()
    {
        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine($"Job2 value {i} is running on thread {Thread.CurrentThread.ManagedThreadId}");
            Thread.Sleep(500);
        }

    }
}
