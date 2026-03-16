public class Main {

    public static void main(String[] args) {

        Car car1 = new Car("Toyota",4,150);
        car1.show();

        Car car2 = new Car(car1);
        car2.changePower(180);
        car2.show();

        System.out.println();

        Lorry lorry = new Lorry("Volvo",6,400,12.5);
        lorry.show();

        System.out.println();

        Bus bus = new Bus("Mercedes",6,300,40);
        bus.show();

        bus.changeSeats(50);
        bus.reassignBrand("MAN");

        System.out.println("After changes:");
        bus.show();
    }
}
