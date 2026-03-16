public class Bus extends Car {

    private int passengerSeats;

    public Bus() {
        super();
        passengerSeats = 0;
    }

    public Bus(String brand, int cylinders, int power, int seats) {
        super(brand, cylinders, power);
        passengerSeats = seats;
    }

    public Bus(Bus other) {
        super(other);
        passengerSeats = other.passengerSeats;
    }

    public int getPassengerSeats() {
        return passengerSeats;
    }

    public void setPassengerSeats(int seats) {
        passengerSeats = seats;
    }

    public void changeSeats(int seats) {
        passengerSeats = seats;
    }

    public void reassignBrand(String newBrand) {
        brand = newBrand;
    }

    @Override
    public void show() {
        super.show();
        System.out.println("Passenger seats: " + passengerSeats);
    }
}
