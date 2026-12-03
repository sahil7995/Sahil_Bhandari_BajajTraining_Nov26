namespace TaskParallelLibraryExample;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine($"Main thread is running on thread {Thread.CurrentThread.ManagedThreadId}");

        //Task t1=new Task(() =>
        //{
            
        //        Console.WriteLine($"Task 1 is running on thread {Thread.CurrentThread.ManagedThreadId}");
      
        //});
        //Task t2 = new Task(() =>
        //{
        //    Console.WriteLine($"Task 2 is running on thread {Thread.CurrentThread.ManagedThreadId}");
        //});
        Task<int> t1=new Task<int>(() => 12*12);
        Task<int> t2 = new Task<int>(() => 15 * 15);
        t1.Start();
        t2.Start();
        Console.WriteLine($"Task 1 result: {t1.Result}");// Wait for Task 1 to complete and get the result
        Console.WriteLine($"Task 2 result: {t2.Result}");// Wait for Task 2 to complete and get the result
        t1.Wait();// Wait for Task 1 to complete
        t2.Wait();// Wait for Task 2 to complete
        Console.WriteLine($"Main thread finished on thread {Thread.CurrentThread.ManagedThreadId}");
    }
}
