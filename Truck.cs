namespace Modul4
{
    public class Truck : IVehicle 
    {
        private int loadCapacity;
        private int axles;

        public Truck(int loadCapacity, int axles) {
            this.loadCapacity = loadCapacity;
            this.axles = axles;
        }

        public void Drive() {
            Console.WriteLine("Грузовик едет. Грузоподъемность: " + loadCapacity + " кг.");
        }

        public void Refuel() {
            Console.WriteLine("Грузовик заправляется дизельным топливом.");
        }
    }

}