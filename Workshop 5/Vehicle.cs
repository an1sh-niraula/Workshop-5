public class Vehicle
{
    public string Brand { get; set; }
    public int Speed { get; set; }

    public virtual void Start()
    {
        Console.WriteLine($"{Brand} is starting...");
    }

    public virtual void Stop()
    {
        Console.WriteLine($"{Brand} is stopping...");
    }

    // Virtual method to allow overriding
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Brand: {Brand}, Speed: {Speed} km/h");
    }
}
