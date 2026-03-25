namespace apbd3;

public class Camera: Device
{
    private int focalLength;
    private int resolutionMPIX;
    public Camera(string name, int focalLength, int resolutionMpix) : base(name)
    {   
        this.focalLength = focalLength;
        this.resolutionMPIX = resolutionMpix;
    }
    
}