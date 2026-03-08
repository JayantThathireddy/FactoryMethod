namespace Exercise9FactoryMethod;

class Program
{
    static void Main(string[] args)
    {
        const double distanceMiles = 0.25; // 1/4 mile drag strip
        Console.Write("Choose first vehicle (CAR/BIKE/TRUCK): ");
        string type1 = Console.ReadLine();
        Console.Write("Choose second vehicle (CAR/BIKE/TRUCK): ");
        string type2 = Console.ReadLine();

        IVehicleFactory factory = new RandomTunedFactory();
        IVehicleFactory unusedFactory = new WeatherAwareFactory("rain");
        IVehicle vehicle1 = factory.CreateVehicle(type1);
        IVehicle vehicle2 = factory.CreateVehicle(type2);
        
        Console.WriteLine("Factory: RandomTunedFactory");
        Console.WriteLine($"\nVehicle Specs:");
        // TODO: Call GetSpecs on each vehicle to display its details.
        vehicle1.GetSpecs();
        vehicle2.GetSpecs();
        Console.WriteLine($"\nStart Your Engines!");
        // TODO: Call StartEngine on each vehicle.
        vehicle1.StartEngine();
        vehicle2.StartEngine();

        Console.WriteLine($"\nRace begins! Distance: {distanceMiles} miles (¼ mile)\n");

        double time1 = CalculateTime(vehicle1.MaxSpeedMph, distanceMiles);
        double time2 = CalculateTime(vehicle2.MaxSpeedMph, distanceMiles);

        Console.WriteLine($"{type1} finished in {time1:F2} seconds");
        Console.WriteLine($"{type2} finished in {time2:F2} seconds\n");

        string winner = time1 == time2 ? "It's a tie!" :
            time1 < time2 ? type1 : type2;

        Console.WriteLine($"Winner: {winner}");
    }
    
    static double CalculateTime(int mph, double distanceMiles)
    {
        double hours = distanceMiles / mph;
        return hours * 3600; // convert hours to seconds
    }
}