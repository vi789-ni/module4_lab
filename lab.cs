using System;
using System.Collections.Generic;

interface ITransport
{
    void Move();
    void FuelUp();
}

class Car : ITransport
{
    public string Model { get; }
    public int Speed { get; }

    public Car(string model, int speed)
    {
        Model = model;
        Speed = speed;
    }

    public void Move()
    {
        Console.WriteLine($"Автомобиль {Model} едет со скоростью {Speed} км/ч.");
    }

    public void FuelUp()
    {
        Console.WriteLine($"Автомобиль {Model} заправляется бензином.");
    }

    public override string ToString() => $"Car: {Model}, Speed: {Speed} км/ч";
}

class Motorcycle : ITransport
{
    public string Model { get; }
    public int Speed { get; }

    public Motorcycle(string model, int speed)
    {
        Model = model;
        Speed = speed;
    }

    public void Move()
    {
        Console.WriteLine($"Мотоцикл {Model} мчится со скоростью {Speed} км/ч.");
    }

    public void FuelUp()
    {
        Console.WriteLine($"Мотоцикл {Model} заправляется бензином.");
    }

    public override string ToString() => $"Motorcycle: {Model}, Speed: {Speed} км/ч";
}

class Plane : ITransport
{
    public string Model { get; }
    public int Speed { get; }

    public Plane(string model, int speed)
    {
        Model = model;
        Speed = speed;
    }

    public void Move()
    {
        Console.WriteLine($"Самолет {Model} летит со скоростью {Speed} км/ч.");
    }

    public void FuelUp()
    {
        Console.WriteLine($"Самолет {Model} заправляется авиационным топливом.");
    }

    public override string ToString() => $"Plane: {Model}, Speed: {Speed} км/ч";
}

class Bicycle : ITransport
{
    public string Model { get; }
    public int Speed { get; }

    public Bicycle(string model, int speed)
    {
        Model = model;
        Speed = speed;
    }

    public void Move()
    {
        Console.WriteLine($"Велосипед {Model} едет со скоростью {Speed} км/ч.");
    }

    public void FuelUp()
    {
        Console.WriteLine($"Велосипед {Model} не требует топлива — только педали.");
    }

    public override string ToString() => $"Bicycle: {Model}, Speed: {Speed} км/ч";
}

abstract class TransportFactory
{
    public abstract ITransport CreateTransport(string model, int speed);
}

class CarFactory : TransportFactory
{
    public override ITransport CreateTransport(string model, int speed) => new Car(model, speed);
}

class MotorcycleFactory : TransportFactory
{
    public override ITransport CreateTransport(string model, int speed) => new Motorcycle(model, speed);
}

class PlaneFactory : TransportFactory
{
    public override ITransport CreateTransport(string model, int speed) => new Plane(model, speed);
}

class BicycleFactory : TransportFactory
{
    public override ITransport CreateTransport(string model, int speed) => new Bicycle(model, speed);
}

class Program
{
    static void Main()
    {
        var transports = new List<ITransport>();

        while (true)
        {
            Console.WriteLine("\nМеню:");
            Console.WriteLine("1. Создать автомобиль");
            Console.WriteLine("2. Создать мотоцикл");
            Console.WriteLine("3. Создать самолет");
            Console.WriteLine("4. Создать велосипед");
            Console.WriteLine("5. Показать все транспортные средства");
            Console.WriteLine("6. Выйти");
            Console.Write("Выберите действие: ");
            var choice = Console.ReadLine();

            TransportFactory factory = null;

            switch (choice)
            {
                case "1":
                    factory = new CarFactory();
                    break;
                case "2":
                    factory = new MotorcycleFactory();
                    break;
                case "3":
                    factory = new PlaneFactory();
                    break;
                case "4":
                    factory = new BicycleFactory();
                    break;
                case "5":
                    if (transports.Count == 0)
                        Console.WriteLine("Нет созданных транспортных средств.");
                    else
                        transports.ForEach(t => Console.WriteLine(t));
                    continue;
                case "6":
                    Console.WriteLine("Выход...");
                    return;
                default:
                    Console.WriteLine("Неверный выбор.");
                    continue;
            }

            Console.Write("Введите модель: ");
            string model = Console.ReadLine();
            Console.Write("Введите скорость (км/ч): ");
            int speed = int.Parse(Console.ReadLine());

            var transport = factory.CreateTransport(model, speed);
            transports.Add(transport);

            Console.WriteLine("Создано: " + transport);
            transport.Move();
            transport.FuelUp();
        }
    }
}
