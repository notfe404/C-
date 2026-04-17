namespace AnimalExample;

class Program
{
    static void Main(string[] args)
    {
        Tiger tiger = new Tiger(100, "tiger");
        tiger.Show();

        Console.WriteLine();

        Lion lion = new Lion(200, "lion");
        lion.Show();

        Console.ReadKey();
    }
}