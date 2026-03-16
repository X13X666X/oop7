using System;

class Lorry : Car
{
    private double loadCapacity;

    public Lorry() : base()
    {
        loadCapacity = 0;
    }

    public Lorry(string brand, int cylinders, int power, double loadCapacity)
        : base(brand, cylinders, power)
    {
        this.loadCapacity = loadCapacity;
    }

    public Lorry(Lorry other) : base(other)
    {
        loadCapacity = other.loadCapacity;
    }

    public double GetLoadCapacity() { return loadCapacity; }
    public void SetLoadCapacity(double value) { loadCapacity = value; }

    public override void Show()
    {
        base.Show();
        Console.WriteLine($"Load capacity: {loadCapacity}");
    }
}