namespace Maintence;

public abstract class Vechile
{
    public string Plate { get; }
    public double Fuel { get; protected set; }

    public Vechile(string plate, double fuel)
    {
        this.Plate = plate;
        this.Fuel = fuel;
    }

    public override string ToString()
    {
        return $"{Plate}: {Fuel}L";
    }

}
