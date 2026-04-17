namespace AnimalExample;

public class Animal
{
    protected int weight;
    protected string name;

    public virtual void Show()
    {
        Console.WriteLine($"Name: {name}, Weight {weight}");
    }

    public void SetMe(int weight, string name)
    {
        this.weight = weight;
        this.name = name;
    }
}