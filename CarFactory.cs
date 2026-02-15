namespace Modul4
{
    public class CarFactory : VehicleFactory 
    {
        private String brand;
        private String model;
        private String fuelType;

        public CarFactory(String brand, String model, String fuelType) {
            this.brand = brand;
            this.model = model;
            this.fuelType = fuelType;
        }

        public override IVehicle CreateVehicle() {
            return new Car(brand, model, fuelType);
        }
    }
}