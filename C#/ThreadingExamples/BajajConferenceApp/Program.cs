using System.Threading.Tasks;
namespace BajajConferenceApp;

internal class Program
{
    static void Main(string[] args)
    {
        Task<List<ConferenceDetails>> conferenceNominations = Task<List<ConferenceDetails>>.Run(() =>
        {
            return new List<ConferenceDetails>()
            {
                new ConferenceDetails() { EmployeeId = 1, EmployeeName = "Pravin", TravellingCity = "Pune", Confirmation = true, Department = "IT" },
                new ConferenceDetails() { EmployeeId = 2, EmployeeName = "Rohit", TravellingCity = "Mumbai", Confirmation = false, Department = "HR" },
                new ConferenceDetails() { EmployeeId = 3, EmployeeName = "Anjali", TravellingCity = "Delhi", Confirmation = true, Department = "Finance" },
                new ConferenceDetails() { EmployeeId = 4, EmployeeName = "Priya", TravellingCity = "Bangalore", Confirmation = false, Department = "Marketing" },
                new ConferenceDetails() { EmployeeId = 5, EmployeeName = "Amit", TravellingCity = "Chennai", Confirmation = true, Department = "Sales" }
            };
        }).ContinueWith(nominations =>
        {
            foreach (var nomini in nominations.Result)
            {
                Console.WriteLine($"Employee ID: {nomini.EmployeeId}, Name: {nomini.EmployeeName}, City: {nomini.TravellingCity}, Confirmation: {nomini.Confirmation}, Department: {nomini.Department}");
            }
            return nominations.Result.Where(n => n.TravellingCity != "Pune").ToList();

        }).ContinueWith(employees =>
        {
            foreach (var nomini in employees.Result) 
            {
                Console.WriteLine($" Employee names: {nomini.EmployeeName} from city {nomini.TravellingCity} will be attending the conference. at ibis hotel");
                
            }
            return employees.Result;
        });
        conferenceNominations.Wait();
        Console.WriteLine("conference nominations processed");
    }
}
