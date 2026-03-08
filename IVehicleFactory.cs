namespace Exercise9FactoryMethod;

public interface IVehicleFactory
{
    IVehicle CreateVehicle(string type);
}