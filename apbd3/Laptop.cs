namespace apbd3;

public class Laptop : Device
{
    private string brand;
    private double screenInches;
    
    
    public Laptop(string name, string brand, double screenInches) : base(name)
    {
        this.brand = brand;
        this.screenInches = screenInches;
        
    }
}