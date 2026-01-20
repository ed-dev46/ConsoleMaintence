namespace Maintence;

public class Car : Vechile, IMaintence
{
    public Car(string plate, double fuel) : base(plate, fuel)
    {
    }

    public bool NeedsMaintence() => Fuel < 20;
    public void Maintence()
    {
        Console.WriteLine("Working on it...");
        Fuel = 100;
    }
}
