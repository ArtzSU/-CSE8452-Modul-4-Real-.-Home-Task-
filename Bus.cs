namespace Modul4
{
    public class Bus : IVehicle
    {

        private int passengerCapacity;
        private bool isElectric;

        public Bus(int passengerCapacity, bool isElectric) {
            this.passengerCapacity = passengerCapacity;
            this.isElectric = isElectric;
        }

        public void Drive() {
            Console.WriteLine("Автобус едет. Вместимость: " + passengerCapacity + " пассажиров.");
        }

        public void Refuel() {
            if (isElectric) {
                Console.WriteLine("Автобус заряжается от электросети.");
            } else {
                Console.WriteLine("Автобус заправляется топливом.");
            }
        }
    }

}