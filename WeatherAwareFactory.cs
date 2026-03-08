namespace Exercise9FactoryMethod;

public class WeatherAwareFactory: IVehicleFactory
{
    private string Condition{get;set;}
    public WeatherAwareFactory(string condition)
    {
        this.Condition = condition.ToUpper();
    }
    
    public IVehicle CreateVehicle(string type)
    {
        if (type == "" || type is null){ throw new ArgumentNullException("Cannot create vehicle without a type"); }

        if (Condition == "RAIN")
        {
            switch (type.ToUpper())
            {
                case "CAR":
                    Car car = new Car();
                    car.MaxSpeedMph = (int)Math.Round(car.MaxSpeedMph * 0.9);
                    return car;
                case "TRUCK":
                    Truck truck = new Truck();
                    truck.MaxSpeedMph = (int)Math.Round(truck.MaxSpeedMph * 0.95);
                    return new Truck();
                case "BIKE":
                    Bike bike = new Bike();
                    bike.MaxSpeedMph = (int)Math.Round(bike.MaxSpeedMph * 0.8);
                    return new Bike();
                default:
                    throw new ArgumentException("Unknown vehicle type");
            }
        }
        else
        {
            throw new Exception("Given weather type is not supported");
        }

    }
}