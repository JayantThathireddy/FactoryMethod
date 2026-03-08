namespace Exercise9FactoryMethod;

public class Bike: IVehicle
{
    public int MaxSpeedMph { get; set; }

    public Bike()
    {
        this.MaxSpeedMph = 80;
    }

    public void StartEngine()
    {
        Console.WriteLine("Bike engine started with a vroom!");
    }

    public void GetSpecs()
    {
        Console.WriteLine("Bike: 2 wheels, Max Speed: " + MaxSpeedMph.ToString() + " mph");
    }
}