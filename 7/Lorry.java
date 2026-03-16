public class Lorry extends Car {

    private double loadCapacity;

    public Lorry() {
        super();
        loadCapacity = 0;
    }

    public Lorry(String brand, int cylinders, int power, double loadCapacity) {
        super(brand, cylinders, power);
        this.loadCapacity = loadCapacity;
    }

    public Lorry(Lorry other) {
        super(other);
        loadCapacity = other.loadCapacity;
    }

    public double getLoadCapacity() {
        return loadCapacity;
    }

    public void setLoadCapacity(double loadCapacity) {
        this.loadCapacity = loadCapacity;
    }

    @Override
    public void show() {
        super.show();
        System.out.println("Load capacity: " + loadCapacity);
    }
}