namespace SENG301Lab1;

public abstract class Vehicle(string colour, int year, double speed)
{
    private double _speed = speed;

    protected string? Colour { get; } = colour;
    protected int Year { get; } = year;
    protected double Speed
    {
        get => _speed;
        private set => _speed = Math.Max(value, 0);
    }

    public abstract void MakeSound();

    public virtual void Accelerate()
    {
        Speed += 5;
        Console.WriteLine("Accelerating...");
    }

    public virtual void Decelerate()
    {
        Speed -= 5;
        Console.WriteLine("Decelerating...");
    }
}

public class Car(string make, string colour, int year, double speed) : Vehicle(colour, year, speed)
{
    private string Make { get; } = make;

    public override void MakeSound() => Console.WriteLine("Vroom Vroom!");

    public override void Accelerate()
    {
        base.Accelerate();
        Console.WriteLine($"The car is accelerating at a speed of {Speed} mph.");
    }

    public override string ToString() => $"{Colour} {Year} {Make} travelling at {Speed} mph";
}

public class Boat(string name, string colour, int year, double speed) : Vehicle(colour, year, speed)
{
    private string Name { get; } = name;

    public override void MakeSound() => Console.WriteLine("Splash Splash!");

    public override void Accelerate()
    {
        base.Accelerate();
        Console.WriteLine($"The boat is accelerating at a speed of {Speed} knots.");
    }

    public override string ToString() => $"{Colour} {Year} {Name} sailing at {Speed} knots";

    public void Anchor()
    {
        if (Speed <= 2)
        {
            base.Decelerate();
            Console.WriteLine("Anchoring the boat. Speed is now 0 knots.");
        }
        else
        {
            Console.WriteLine("Cannot anchor while the boat is moving too fast!");
        }  
    }
}