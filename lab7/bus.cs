using System;

class Bus : Car
{
    private int passengerSeats;

    public Bus() : base()
    {
        passengerSeats = 0;
    }

    public Bus(string brand, int cylinders, int power, int seats)
        : base(brand, cylinders, power)
    {
        passengerSeats = seats;
    }

    public Bus(Bus other) : base(other)
    {
        passengerSeats = other.passengerSeats;
    }

    public int GetPassengerSeats() { return passengerSeats; }
    public void SetPassengerSeats(int seats) { passengerSeats = seats; }

    public void ChangeSeats(int seats)
    {
        passengerSeats = seats;
    }

    public void ReassignBrand(string newBrand)
    {
        brand = newBrand;
    }

    public override void Show()
    {
        base.Show();
        Console.WriteLine($"Passenger seats: {passengerSeats}");
    }
}