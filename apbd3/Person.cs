namespace apbd3;

public class Person
{
    private static int staticInt;
    private int id;
    private string name;
    private string surname;
    protected UserType userType;
    protected List<Device> devices;

    public Person(string name, string surname)
    {
        this.id = staticInt++;
        this.name = name;
        this.surname = surname;
    }
    
    
    
}