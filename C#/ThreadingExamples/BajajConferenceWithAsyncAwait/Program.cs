using System.Globalization;
using System.Threading.Tasks;
namespace BajajConferenceWithAsyncAwait;

internal class Program
{
    static async Task Main(string[] args)
    {
        var nominations = await GetAllNominationsAsync();
        var filteredEmployees = await GetFilteredNominationsAsync("Pune", nominations);
        var flightBookingEmployeesList = await BookFlightTicketsAsync(filteredEmployees);
        var hotelBookingEmployeesList = await BookHotelAsync( filteredEmployees);

    }
    private static Task<List<ConferenceDetails>> GetAllNominationsAsync()
    {
        return Task<List<ConferenceDetails>>.Run(() =>
        {
            return new List<ConferenceDetails>()
            {
                new ConferenceDetails() { EmployeeId = 1, EmployeeName = "Pravin", TravellingCity = "Pune", Confirmation = true, Department = "IT" },
                new ConferenceDetails() { EmployeeId = 2, EmployeeName = "Rohit", TravellingCity = "Mumbai", Confirmation = false, Department = "HR" },
                new ConferenceDetails() { EmployeeId = 3, EmployeeName = "Anjali", TravellingCity = "Delhi", Confirmation = true, Department = "Finance" },
                new ConferenceDetails() { EmployeeId = 4, EmployeeName = "Priya", TravellingCity = "Bangalore", Confirmation = false, Department = "Marketing" },
                new ConferenceDetails() { EmployeeId = 5, EmployeeName = "Amit", TravellingCity = "Chennai", Confirmation = true, Department = "Sales" }
            };
        });
    }
    private static Task<List<ConferenceDetails>> GetFilteredNominationsAsync(string filterCity,List<ConferenceDetails> nominations)
    {
        foreach (var employee in nominations)
        {
            Console.WriteLine($"Employee ID: {employee.EmployeeId}, Name: {employee.EmployeeName}, City: {employee.TravellingCity}, Confirmation: {employee.Confirmation}, Department: {employee.Department}");

        }
        return Task.Run(() =>
        {
            return nominations.Where(n => n.TravellingCity != filterCity).ToList();
        });
    
    }
    private static Task<List<ConferenceDetails>> BookFlightTicketsAsync( List<ConferenceDetails> nominations)
    {
        foreach (var employee in nominations)
        {
            Console.WriteLine($"Employee name: {employee.EmployeeName} from department {employee.Department} will fly from {employee.TravellingCity} to pune ");
        }
        return Task.Run(() =>
        {
            return nominations;
        });

    }
    private static Task<List<ConferenceDetails>> BookHotelAsync( List<ConferenceDetails> nominations)
    {
        foreach (var employee in nominations)
        {
            Console.WriteLine($"employee name: {employee.EmployeeName} from department {employee.Department} will stay at IBIS Hotel");
        }
        return Task.Run(() =>
        {
            return nominations;
        });

    }
}
