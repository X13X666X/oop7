using System;

class Car
{
    protected string brand;
    protected int cylinders;
    protected int power;

    public Car()
    {
        brand = "Unknown";
        cylinders = 0;
        power = 0;
    }

    public Car(string brand, int cylinders, int power)
    {
        this.brand = brand;
        this.cylinders = cylinders;
        this.power = power;
    }

    public Car(Car other)
    {
        brand = other.brand;
        cylinders = other.cylinders;
        power = other.power;
    }

    public string GetBrand() { return brand; }
    public int GetCylinders() { return cylinders; }
    public int GetPower() { return power; }

    public void SetBrand(string brand) { this.brand = brand; }
    public void SetCylinders(int cylinders) { this.cylinders = cylinders; }
    public void SetPower(int power) { this.power = power; }

    public void ChangePower(int newPower)
    {
        power = newPower;
    }

    // Переприсвоєння
    public void Assign(Car other)
    {
        brand = other.brand;
        cylinders = other.cylinders;
        power = other.power;
    }

    public virtual void Show()
    {
        Console.WriteLine($"Brand: {brand}, Cylinders: {cylinders}, Power: {power}");
    }
}