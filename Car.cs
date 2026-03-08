namespace Exercise9FactoryMethod;

public class Car : IVehicle
{
    public int MaxSpeedMph { get; set; }

    public Car()
    {
        this.MaxSpeedMph = 120;
    }

    public void StartEngine()
    {
        Console.WriteLine("Car engine started with a roar!");
    }

    public void GetSpecs()
    {
        Console.WriteLine("Car: 4 wheels, Max Speed: " + MaxSpeedMph.ToString() + " mph");
    }
}
