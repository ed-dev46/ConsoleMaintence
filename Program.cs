using Maintence;

List<IMaintence> maintences = new List<IMaintence>
{
    new Car("ABC", 50.0),
    new IndustrialMachine("345", 36),
    new Car("CDF", 20.0),
    new Car("ZYX", 50.0),
    new IndustrialMachine("123", 2),
    new Car("RTA", 10.0),
    new IndustrialMachine("603", 32)
};

foreach (var item in maintences)
{
    Console.WriteLine($"{item}\n Checking if needs repair...");
    if (item.NeedsMaintence())
    {
        item.Maintence();
    } else
    {
        Console.WriteLine("Everything is ok!");
    }
    Console.WriteLine("__________________________\n");
}

Console.WriteLine("End");
Console.ReadKey();