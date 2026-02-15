namespace Modul4
{
    public class Car : IVehicle
    {
        private String brand;
        private String model;
        private String fuelType;

        public Car(String brand, String model, String fuelType) {
            this.brand = brand;
            this.model = model;
            this.fuelType = fuelType;
        }

        public void Drive() {
            Console.WriteLine("Автомобиль " + brand + " " + model + " движется.");
        }

        public void Refuel() {
            Console.WriteLine("Автомобиль заправляется топливом: " + fuelType);
       }
    }
}