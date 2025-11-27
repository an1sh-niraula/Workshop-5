public class Car : Vehicle_Abstract
{
    //public int Seats { get; set; }

    //public override void DisplayInfo()
    //{
    //    Console.WriteLine($"Car Brand: {Brand}, Speed: {Speed} km/h, Seats: {Seats}");
    //}

    public override void StartEngine()
    {
        Console.WriteLine("Car engine has started.");
    }

    public override void StopEngine()
    {
        Console.WriteLine("Car engine has stopped.");
    }

}
