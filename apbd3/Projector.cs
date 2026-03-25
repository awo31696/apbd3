namespace apbd3;

public class Projector: Device
{
    private string matrix;
    private int resolutionx;
    private int resolutiony;
    public Projector(string name, string matrix, int resolutionx, int resolutiony) : base(name)
    {
        this.matrix = matrix;
        this.resolutionx = resolutionx;
        this.resolutiony = resolutiony;
    }
    
}