namespace Exercise9FactoryMethod;

public class RandomTunedFactory: IVehicleFactory
{
    public RandomTunedFactory() {}
    public IVehicle CreateVehicle(string type)
    {
        if (type == "" || type is null){ throw new ArgumentNullException("Cannot create vehicle without a type"); }
        Random rnd = new Random();
        switch (type.ToUpper())
        {
            case "CAR":
                Car car = new Car();
                car.MaxSpeedMph = rnd.Next(100, 141);
                return car;
            case "TRUCK":
                Truck truck = new Truck();
                truck.MaxSpeedMph = rnd.Next(80, 101);
                return truck;
            case "BIKE":
                Bike bike = new Bike();
                bike.MaxSpeedMph = rnd.Next(90, 121);
                return bike;
            default:
                throw new ArgumentException("Unknown vehicle type");
        }
    }
}