using System.Collections.Generic;

public class ElectronicsStore
{
    private List<ElectronicDevice> devices = new List<ElectronicDevice>();

    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
        Console.WriteLine($"{device.Brand} added to the store.");
    }

    public void RemoveDevice(ElectronicDevice device)
    {
        devices.Remove(device);
        Console.WriteLine($"{device.Brand} removed from the store.");
    }

    public void ShowAllDeviceDetails()
    {
        Console.WriteLine("\nStore Inventory:");

        foreach (ElectronicDevice device in devices)
        {
            device.ShowInfo();

            // Downcasting to call child-specific features
            if (device is Laptop)
            {
                ((Laptop)device).TurnOnBattery();
            }
            else if (device is Smartphone)
            {
                ((Smartphone)device).EnableCamera();
            }

            Console.WriteLine("----------------------------------");
        }
    }
}
