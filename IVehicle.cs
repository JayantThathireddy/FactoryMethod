namespace Exercise9FactoryMethod;

public interface IVehicle
{
    int MaxSpeedMph { get; set; }
    void StartEngine();
    void GetSpecs();
}