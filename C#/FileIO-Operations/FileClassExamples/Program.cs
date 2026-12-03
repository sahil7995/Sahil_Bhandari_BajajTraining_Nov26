namespace FileClassExamples;

internal class Program
{
    static void Main(string[] args)
    {
        string path = @"C:\Users\SAHIL BHANDARI\OneDrive\Desktop\Bajaj Training\File IO operations\Logs.txt";
        using(StreamWriter SW = new StreamWriter(path, true))
        {
            SW.WriteLine("This is a log entry created at " + DateTime.Now);
            SW.Close();
        }
        using(StreamReader SR = new StreamReader(path))
        {
            //Console.WriteLine(SR.ReadToEnd());
            while(SR.Peek() > 0)
            {
                Console.WriteLine(SR.ReadLine());
            }
            SR.Close();
        }
        //if(!File.Exists(path))
        //{
        //    var FS=File.Create(path);
        //    FS.Close();

        //}
        ////StreamWriter SW = File.AppendText(path);
        ////SW.WriteLine("This is a log entry created at " + DateTime.Now );
        ////SW.Close();
        //File.WriteAllLines(path, ["One", "Two", "Three", "Four","five"]);
        //foreach (var item in File.ReadAllLines(path))
        //{
        //    Console.WriteLine(item);
        //}
        //File.Copy(path,"hello.txt");
        //File.Delete("hello.txt");


    }
}
