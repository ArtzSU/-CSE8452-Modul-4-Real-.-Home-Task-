namespace Modul4
{
    public class Motorcycle : IVehicle
    {

        private String type;
        private int engineVolume;

        public Motorcycle(String type, int engineVolume) {
            this.type = type;
            this.engineVolume = engineVolume;
        }

        public void Drive() {
            Console.WriteLine("Мотоцикл (" + type + ", " + engineVolume + "cc) едет.");
        }

        public void Refuel() {
            Console.WriteLine("Мотоцикл заправляется бензином.");
        }
    }  
}