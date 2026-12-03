namespace StackExample;

internal class Program
{
    static void Main(string[] args)
    {
        //Stack<string> books = new Stack<string>();
        //books.Push("Book 1");
        //books.Push("Book 2");
        //books.Push("Book 3");
        //books.Pop();
        //foreach (var item in books)
        //{
        //    Console.WriteLine(item);
        //}

        Queue<string> queue = new Queue<string>();
        queue.Enqueue("Item 1");
        queue.Enqueue("Item 2");
        queue.Enqueue("Item 3");
        queue.Dequeue();
        foreach (var item in queue)
        {
            Console.WriteLine(item);
        }
    }
}
