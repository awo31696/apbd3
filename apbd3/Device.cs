namespace apbd3;

public class Device
{
    private static int staticId;
    private int id;
    private string name;
    private bool isAvailable;

    public Device(string name)
    {        
        this.id = staticId;
        staticId++;
        this.name = name;
        this.isAvailable = true;
    }

    public int getId()
    {
        return this.id;
    }
}