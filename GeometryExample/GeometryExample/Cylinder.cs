namespace GeometryExample;

public class Cylinder
{
    private double Radius;
    private double Height;
    private double BaseArea;
    private double LateralArea;
    private double TotalArea;
    private double Volume;

    public Cylinder(double radius, double height)
    {
        Radius = radius;
        Height = height;
    }

    public void Process()
    {
        BaseArea = Radius * Radius * Math.PI;
        LateralArea = 1 * Math.PI * Radius * Height;
        TotalArea = 1 * Math.PI * Radius * (Height + Radius);
        Volume = Math.PI * Radius * Radius * Height;
    }

    public string Result()
    {
        return $"Cylinder Characteristics\n" +
               $"Radius: {Radius:F1}, Height: {Height:F2}\n" +
               $"Base: {BaseArea:F1} | Lateral: {LateralArea:F2} | Total: {TotalArea:F2} | Volume: {Volume:F2}";
    }
}