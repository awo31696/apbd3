namespace apbd3;

public class Student : Person
{
    private string sNumber;
    
    public Student(string name, string surname, string sNumber) : base(name, surname)
    {
        userType = UserType.STUDENT;
        this.sNumber = sNumber;
        devices = new List<Device>(2);
    }
}