namespace apbd3;

public class Employee : Person
{

    private List<string> teachingSubjects;
    
    public Employee(string name, string surname) : base(name, surname)
    {
        userType = UserType.EMPLOYEE;
        devices = new List<Device>(5);
    }

    public void addTeachingSubject(string subject)
    {
        teachingSubjects.Add(subject);
    }
    
    
    
}