namespace BajajInterviewApp;

public delegate void ApplicationDelegate();
internal class Student
{
    private readonly string _CompanyName; //can only be changed inside ctor     , D.I
    public Student()
    {
        _CompanyName = "Bajaj Finserv Ltd";
    }
    private int _StudentId;

    public int StudentId
    {
        get { return _StudentId; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Student Id must be greater than Zero");

            }
            _StudentId = value;
        }
    }

    //auto implemented property
    public string StudentName { get; set;  } =string.Empty; //auto implemented string should have non nullable value
    public int TotalMarks { get; set; }
    //public string CalculateResult(int tMarks,out string applyMessage) //out is used to return multiple values and out param must be defined 
    //{
    //    if (tMarks > 70)
    //    {
    //        applyMessage = "no message";
    //        return $"Student {StudentName} has been selected in {_CompanyName}!";
    //    }
    //    else
    //    {
    //        applyMessage = "you cannot apply for 6 months";
    //        return $"Student {StudentName} has been rejected in {_CompanyName}!";
    //    }
    //}

    //public string CalculateResult(int tMarks, ref string applyMessage) // ref is used to modify the value accross all the program 
    //{
    //    if (tMarks > 70)
    //    {
    //        Console.WriteLine(applyMessage);

    //        return $"Student {StudentName} has been selected in {_CompanyName}!";
    //    }
    //    else
    //    {
    //        applyMessage = "you cannot apply for 6 months";
    //         Console.WriteLine(applyMessage);
    //        return $"Student {StudentName} has been rejected in {_CompanyName}!";
    //    }
    //}

    public void InterviewCities(params string[] cities)
    {
        for (int i = 0; i < cities.Length; i++)
        {
            Console.WriteLine($"bajaj interview is scheduled in city{cities[i]}");
        }
    }
}
