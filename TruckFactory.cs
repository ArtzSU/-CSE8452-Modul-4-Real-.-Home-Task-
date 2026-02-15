namespace Modul4
{
    public class TruckFactory : VehicleFactory 
    {
        private int loadCapacity;
        private int axles;

        public TruckFactory(int loadCapacity, int axles) {
            this.loadCapacity = loadCapacity;
            this.axles = axles;
        }

        public override IVehicle CreateVehicle() {
            return new Truck(loadCapacity, axles);
        }
    }
}