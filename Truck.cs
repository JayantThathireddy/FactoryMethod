namespace Exercise9FactoryMethod;

public class Truck: IVehicle
{
    public int MaxSpeedMph { get; set; }

    public Truck()
    {
        this.MaxSpeedMph = 60;
    }

    public void StartEngine()
    {
        Console.WriteLine("Truck engine started with a heavy rumble!");
    }

    public void GetSpecs()
    {
        Console.WriteLine("Truck: 6 wheels, Max Speed: " + MaxSpeedMph.ToString() + " mph");
    }
}