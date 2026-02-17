namespace SENG301Lab1;

public class Program
{
    public static void Main(string[] args)
    {
        var toyota = new Car("Toyota", "Yellow", 2015, 45.0);
        Console.WriteLine($"{toyota}");
        toyota.Accelerate();
    }

    private static Vehicle CreateVehicle()
    {
        var random = new Random();
        return random.Next(2) switch
        {
            0 => new Car("Toyota Corolla", "Blue", 2019, 55.0),
            1 => new Boat("Wave Rider", "Blue", 2021, 25.0),
            _ => throw new Exception("Unexpected random value"),
        };
    }
}