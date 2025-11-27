namespace Workshop_5
{
    internal class Program
    {
        //TASK - 1:
        //static void Main(string[] args)
        //{
        //    BankAccount acc1 = new BankAccount("ACC12345", 5000);

        //    Console.WriteLine($"Account Number: {acc1.AccountNumber}");
        //    Console.WriteLine($"Initial Balance: {acc1.Balance}");

        //    acc1.Deposit(2000);
        //    acc1.Withdraw(1500);

        //    Console.WriteLine($"Remaining Balance: {acc1.Balance}");
        //    Console.ReadLine();
        //}

        //TASK - 2:
        //static void Main(string[] args)
        //{
        //    Car car = new Car()
        //    {
        //        Brand = "Toyota",
        //        Speed = 180,
        //        Seats = 5
        //    };

        //    Motorcycle bike = new Motorcycle()
        //    {
        //        Brand = "Yamaha",
        //        Speed = 150,
        //        HasCarrier = true
        //    };

        //    // Demonstrating code reusability
        //    car.Start();
        //    car.DisplayInfo();
        //    car.Stop();
        //    Console.WriteLine();

        //    bike.Start();
        //    bike.DisplayInfo();
        //    bike.Stop();

        //    Console.ReadLine();
        //}

        //TASK - 3:
        //static void Main(string[] args)
        //{
        //    Printer p = new Printer();

        //    p.Print("My Name Is Anish Niraula");
        //    p.Print(123);
        //    p.Print("Itahari International College", 3);

        //    Console.ReadLine();
        //}

        //TASK - 3:

        //static void Main(string[] args)
        //{
        //    NepaliTeacher nepali = new NepaliTeacher();
        //    nepali.Name = "Mr. Anish";
        //    Console.WriteLine($"Teacher: {nepali.Name}");
        //    nepali.Teaching();
        //    nepali.SalaryInfo();
        //    Console.WriteLine();

        //    EnglishTeacher english = new EnglishTeacher();
        //    english.Name = "Mrs. Niraula";
        //    Console.WriteLine($"Teacher: {english.Name}");
        //    english.Teaching(); // Inherited behavior
        //    english.SalaryInfo();

        //    Console.ReadLine();
        //}

        // Task - 4:
        //static void Main(string[] args)
        //{
        //    Car car = new Car();
        //    Bike bike = new Bike();

        //    Console.WriteLine("CAR:");
        //    car.Display();
        //    car.StartEngine();
        //    car.StopEngine();

        //    Console.WriteLine();

        //    Console.WriteLine("BIKE:");
        //    bike.Display();
        //    bike.StartEngine();
        //    bike.StopEngine();

        //    Console.ReadLine();
        //}

        // Task - 5:
        static void Main(string[] args)
        {
            ElectronicsStore store = new ElectronicsStore();

            Laptop laptop = new Laptop("HP", 1200);
            Smartphone phone = new Smartphone("iPhone", 1500);

            store.AddDevice(laptop);
            store.AddDevice(phone);

            store.ShowAllDeviceDetails();

            Console.ReadLine();
        }

    }
}
