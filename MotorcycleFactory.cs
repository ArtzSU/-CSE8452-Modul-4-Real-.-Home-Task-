namespace Modul4
{
    public class MotorcycleFactory : VehicleFactory
    {
        private String type;
        private int engineVolume;

        public MotorcycleFactory(String type, int engineVolume) {
            this.type = type;
            this.engineVolume = engineVolume;
        }

        public override IVehicle CreateVehicle() {
            return new Motorcycle(type, engineVolume);
        }
    }
}