using System.Globalization;
using System.Security.Cryptography.X509Certificates;

namespace BajajInterviewApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bajaj interview app");
            try
            {
                //Student student = new();
                //student.StudentId = 33;
                //student.StudentName = "John Doe";
                //student.TotalMarks = 72;
                //string companyRule;
                //Console.WriteLine(student.CalculateResult(student.TotalMarks,out companyRule));

                Student student = new();
                student.StudentId = 33;
                student.StudentName = "John Doe";
                student.TotalMarks = 72;
                string companyRule = "Congratulations";
                //string[] cities = { "pune", "chennai", "bangalore" };
                //student.InterviewCities(cities);
                //Console.WriteLine(student.CalculateResult(student.TotalMarks, ref companyRule));
                student.InterviewCities("pune", "chennai", "bangalore");

            }
            catch (ArgumentException a)
            {
                Console.WriteLine(a.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
            finally
            {
                Console.WriteLine("Progam execution completed");
            }
        }
            public static void Selection()
        {
            Console.WriteLine("selected candidate record into mysql");
        }
        public static void Rejection()
        {
            Console.WriteLine("rejected candidate record into oracle");
        }
        }
    
}
