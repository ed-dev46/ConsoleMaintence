namespace Maintence;

public class IndustrialMachine : IMaintence
{

    public string Serial { get; }
    public int UsesSinceLastMaintence { get; protected set; }

    public IndustrialMachine(string serial, int usesSinceLastMaintence)
    {
        this.Serial = serial;
        this.UsesSinceLastMaintence = usesSinceLastMaintence;
    }

    public bool NeedsMaintence() => UsesSinceLastMaintence > 10;

    public void Maintence() 
    {
        Console.WriteLine("Working on it...");
        UsesSinceLastMaintence = 0;
    }

    public override string ToString()
    {
        return $"{Serial}: {UsesSinceLastMaintence}x";
    }


}
