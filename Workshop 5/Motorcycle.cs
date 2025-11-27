public class Motorcycle : Vehicle
{
    public bool HasCarrier { get; set; }

    public override void DisplayInfo()
    {
        string carrierInfo = HasCarrier ? "Has Carrier" : "No Carrier";
        Console.WriteLine($"Motorcycle Brand: {Brand}, Speed: {Speed} km/h, {carrierInfo}");
    }

}
