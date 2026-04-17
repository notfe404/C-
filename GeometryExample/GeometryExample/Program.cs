namespace GeometryExample;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the dimensions of the cylinder");

        Console.Write("Radius: ");
        double radius = double.Parse(Console.ReadLine());

        Console.Write("Height: ");
        double height = double.Parse(Console.ReadLine());

        Console.WriteLine();

        Cylinder cylinder = new Cylinder(radius, height);
        cylinder.Process();
        Console.WriteLine(cylinder.Result());

        Console.ReadKey();
    }
}