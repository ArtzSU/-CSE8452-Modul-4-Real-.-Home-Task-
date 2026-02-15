using System;

namespace Modul4
{
    class Program
    {
        static void Main(string[] args)
        {
            VehicleFactory? factory = null;

            Console.WriteLine("Выберите тип транспорта:");
            Console.WriteLine("1 - Автомобиль");
            Console.WriteLine("2 - Мотоцикл");
            Console.WriteLine("3 - Грузовик");
            Console.WriteLine("4 - Автобус");

            int choice = int.Parse(Console.ReadLine() ?? "0");

            switch (choice)
            {
                case 1:
                    Console.Write("Марка: ");
                    string brand = Console.ReadLine() ?? "";;

                    Console.Write("Модель: ");
                    string model = Console.ReadLine() ?? "";;

                    Console.Write("Тип топлива: ");
                    string fuel = Console.ReadLine() ?? "";;

                    factory = new CarFactory(brand, model, fuel);
                    break;

                case 2:
                    Console.Write("Тип мотоцикла: ");
                    string type = Console.ReadLine() ?? "";;

                    Console.Write("Объем двигателя: ");
                    int volume = int.Parse(Console.ReadLine() ?? "0");

                    factory = new MotorcycleFactory(type, volume);
                    break;

                case 3:
                    Console.Write("Грузоподъемность (кг): ");
                    int capacity = int.Parse(Console.ReadLine() ?? "0");

                    Console.Write("Количество осей: ");
                    int axles = int.Parse(Console.ReadLine() ?? "0");

                    factory = new TruckFactory(capacity, axles);
                    break;

                case 4:
                    Console.Write("Вместимость пассажиров: ");
                    int passengers = int.Parse(Console.ReadLine() ?? "0");

                    Console.Write("Электрический? (true/false): ");
                    bool electric = bool.Parse(Console.ReadLine() ?? "0");

                    factory = new BusFactory(passengers, electric);
                    break;

                default:
                    Console.WriteLine("Неверный выбор.");
                    return;
            }   

            IVehicle vehicle = factory.CreateVehicle();
            vehicle.Drive();
            vehicle.Refuel();
        }
    }
}