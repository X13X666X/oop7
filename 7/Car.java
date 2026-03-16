public class Car {

    protected String brand;
    protected int cylinders;
    protected int power;

    public Car() {
        brand = "Unknown";
        cylinders = 0;
        power = 0;
    }

    public Car(String brand, int cylinders, int power) {
        this.brand = brand;
        this.cylinders = cylinders;
        this.power = power;
    }

    public Car(Car other) {
        this.brand = other.brand;
        this.cylinders = other.cylinders;
        this.power = other.power;
    }

    public String getBrand() { return brand; }
    public int getCylinders() { return cylinders; }
    public int getPower() { return power; }

    public void setBrand(String brand) { this.brand = brand; }
    public void setCylinders(int cylinders) { this.cylinders = cylinders; }
    public void setPower(int power) { this.power = power; }

    public void changePower(int newPower) {
        power = newPower;
    }

    public void assign(Car other) {
        brand = other.brand;
        cylinders = other.cylinders;
        power = other.power;
    }

    public void show() {
        System.out.println("Brand: " + brand +
                " Cylinders: " + cylinders +
                " Power: " + power);
    }
}
