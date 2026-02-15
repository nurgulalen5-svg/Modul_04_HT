using System;

namespace TransportSystem
{
    // Интерфейс для всех транспортных средств
    interface IVehicle
    {
        void Drive(); // для движения транспорта
        void Refuel(); // для заправки транспорта
    }

    // Класс Автомобиль
    class Car : IVehicle
    {
        public string Brand { get; } // Марка автомобиля
        public string Model { get; } // Модель автомобиля
        public string FuelType { get; } // Тип топлива

        public Car(string brand, string model, string fuelType)
        {
            Brand = brand ?? throw new ArgumentNullException(nameof(brand)); 
            Model = model ?? throw new ArgumentNullException(nameof(model)); 
            FuelType = fuelType ?? throw new ArgumentNullException(nameof(fuelType)); 
        }

        public void Drive()
        {
            Console.WriteLine($"Автомобиль {Brand} {Model} едет по дороге.");
        }

        public void Refuel()
        {
            Console.WriteLine($"Автомобиль {Brand} {Model} заправляется {FuelType}.");
        }
    }

    // Класс Мотоцикл
    class Motorcycle : IVehicle
    {
        public string Type { get; } // Тип мотоцикла 
        public double EngineSize { get; } // Объем двигателя

        public Motorcycle(string type, double engineSize)
        {
            Type = type ?? throw new ArgumentNullException(nameof(type));
            EngineSize = engineSize;
        }

        public void Drive()
        {
            Console.WriteLine($"Мотоцикл типа {Type} с объемом двигателя {EngineSize} л. едет по трассе.");
        }

        public void Refuel()
        {
            Console.WriteLine($"Мотоцикл типа {Type} заправляется бензином.");
        }
    }

    // Класс Грузовик
    class Truck : IVehicle
    {
        public double LoadCapacity { get; } // Грузоподъемность
        public int Axles { get; } // Количество осей

        public Truck(double loadCapacity, int axles)
        {
            LoadCapacity = loadCapacity;
            Axles = axles;
        }

        public void Drive()
        {
            Console.WriteLine($"Грузовик с грузоподъемностью {LoadCapacity} тонн и {Axles} осями едет по шоссе.");
        }

        public void Refuel()
        {
            Console.WriteLine($"Грузовик заправляется дизельным топливом.");
        }
    }

    // Класс Автобус
    class Bus : IVehicle
    {
        public int PassengerCapacity { get; } // Вместимость пассажиров

        public Bus(int passengerCapacity)
        {
            PassengerCapacity = passengerCapacity;
        }

        public void Drive()
        {
            Console.WriteLine($"Автобус с вместимостью {PassengerCapacity} пассажиров едет по маршруту.");
        }

        public void Refuel()
        {
            Console.WriteLine($"Автобус заправляется газом.");
        }
    }

    abstract class VehicleFactory
    {
        public abstract IVehicle CreateVehicle();
    }

    // Фабрика для создания автомобилей
    class CarFactory : VehicleFactory
    {
        private readonly string _brand; // Марка автомобиля
        private readonly string _model; // Модель автомобиля
        private readonly string _fuelType; // Тип топлива

        public CarFactory(string brand, string model, string fuelType)
        {
            _brand = brand ?? throw new ArgumentNullException(nameof(brand)); 
            _model = model ?? throw new ArgumentNullException(nameof(model)); 
            _fuelType = fuelType ?? throw new ArgumentNullException(nameof(fuelType)); 
        }

        public override IVehicle CreateVehicle()
        {
            return new Car(_brand, _model, _fuelType);
        }
    }

    // Фабрика для создания мотоциклов
    class MotorcycleFactory : VehicleFactory
    {
        private readonly string _type; // Тип мотоцикла
        private readonly double _engineSize; // Объем двигателя

        public MotorcycleFactory(string type, double engineSize)
        {
            _type = type ?? throw new ArgumentNullException(nameof(type)); 
            _engineSize = engineSize;
        }

        public override IVehicle CreateVehicle()
        {
            return new Motorcycle(_type, _engineSize);
        }
    }

    // Фабрика для создания грузовиков
    class TruckFactory : VehicleFactory
    {
        private readonly double _loadCapacity; // Грузоподъемность
        private readonly int _axles; // Количество осей

        public TruckFactory(double loadCapacity, int axles)
        {
            _loadCapacity = loadCapacity;
            _axles = axles;
        }

        public override IVehicle CreateVehicle()
        {
            return new Truck(_loadCapacity, _axles);
        }
    }

    // Фабрика для создания автобусов
    class BusFactory : VehicleFactory
    {
        private readonly int _passengerCapacity; // Вместимость пассажиров

        public BusFactory(int passengerCapacity)
        {
            _passengerCapacity = passengerCapacity;
        }

        public override IVehicle CreateVehicle()
        {
            return new Bus(_passengerCapacity);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Выберите тип транспорта:");
            Console.WriteLine("1 - Автомобиль");
            Console.WriteLine("2 - Мотоцикл");
            Console.WriteLine("3 - Грузовик");
            Console.WriteLine("4 - Автобус");

            int choice = int.Parse(Console.ReadLine()); // Чтение выбора пользователя

            VehicleFactory factory = null; // Переменная для хранения фабрики

            switch (choice)
            {
                case 1:
                    Console.Write("Введите марку автомобиля: ");
                    string brand = Console.ReadLine();
                    Console.Write("Введите модель автомобиля: ");
                    string model = Console.ReadLine();
                    Console.Write("Введите тип топлива: ");
                    string fuelType = Console.ReadLine();
                    factory = new CarFactory(brand, model, fuelType);
                    break;

                case 2:
                    Console.Write("Введите тип мотоцикла: ");
                    string type = Console.ReadLine();
                    Console.Write("Введите объем двигателя: ");
                    double engineSize = double.Parse(Console.ReadLine());
                    factory = new MotorcycleFactory(type, engineSize);
                    break;

                case 3:
                    Console.Write("Введите грузоподъемность грузовика: ");
                    double loadCapacity = double.Parse(Console.ReadLine());
                    Console.Write("Введите количество осей: ");
                    int axles = int.Parse(Console.ReadLine());
                    factory = new TruckFactory(loadCapacity, axles);
                    break;

                case 4:
                    Console.Write("Введите вместимость автобуса: ");
                    int passengerCapacity = int.Parse(Console.ReadLine());
                    factory = new BusFactory(passengerCapacity);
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