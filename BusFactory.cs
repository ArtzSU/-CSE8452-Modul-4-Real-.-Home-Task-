namespace Modul4
{
    public class BusFactory : VehicleFactory 
    {
        private int passengerCapacity;
        private bool isElectric;

        public BusFactory(int passengerCapacity, bool isElectric) {
            this.passengerCapacity = passengerCapacity;
            this.isElectric = isElectric;
        }

        public override IVehicle CreateVehicle() {
            return new Bus(passengerCapacity, isElectric);
        }
    }
}