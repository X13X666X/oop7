using System;

class Program
{
    static void Main()
    {
        Car car1 = new Car("Toyota", 4, 150);
        car1.Show();

        Car car2 = new Car(car1);
        car2.ChangePower(180);
        car2.Show();

        Console.WriteLine();

        Lorry lorry = new Lorry("Volvo", 6, 400, 12.5);
        lorry.Show();

        Console.WriteLine();

        Bus bus = new Bus("Mercedes", 6, 300, 40);
        bus.Show();

        bus.ChangeSeats(50);
        bus.ReassignBrand("MAN");

        Console.WriteLine("After changes:");
        bus.Show();
    }
}