using System;
using System.Text;

namespace TransportAndClothingApp
{

    class Transport
    {
        public string Model { get; set; }
        public Transport(string model) { Model = model; }

        // Віртуальний метод для розрахунку прибутку (загальний для всіх)
        public virtual double CalculateNetProfit() { return 0; }

        public void ShowInfo()
        {
            Console.WriteLine($"Транспорт: {Model} | Прибуток: {CalculateNetProfit()} грн");
        }
    }

    class CargoTransport : Transport
    {
        public double Weight { get; set; }
        public double Rate { get; set; }
        public CargoTransport(string model, double weight, double rate) : base(model)
        {
            Weight = weight;
            Rate = rate;
        }
        public override double CalculateNetProfit() => Weight * Rate; // Вантажний розрахунок
    }

    class PassengerTransport : Transport
    {
        public int Passengers { get; set; }
        public double TicketPrice { get; set; }
        public PassengerTransport(string model, int pass, double price) : base(model)
        {
            Passengers = pass;
            TicketPrice = price;
        }
        public override double CalculateNetProfit() => Passengers * TicketPrice; // Пасажирський розрахунок
    }

    class Clothing
    {
        public string Name { get; set; }
        public Clothing(string name) { Name = name; }
        public virtual void ShowCare() { Console.WriteLine($"{Name}: Стандартне прання."); }
    }

    class Shirt : Clothing
    {
        public Shirt(string name) : base(name) { }
        public override void ShowCare() { Console.WriteLine($"{Name}: Прасувати при 110 градусах."); }
    }

    class Coat : Clothing
    {
        public Coat(string name) : base(name) { }
        // Використовує метод базового класу (немає override)
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("--- ВИКОНАННЯ ЗАВДАННЯ №1 ---");
            Transport t1 = new CargoTransport("Вантажівка MAN", 15, 200);
            Transport t2 = new PassengerTransport("Автобус Богдан", 25, 15);
            t1.ShowInfo();
            t2.ShowInfo();

            Console.WriteLine("\n--- ВИКОНАННЯ ЗАВДАННЯ №2 ---");
            Clothing c1 = new Shirt("Сорочка");
            Clothing c2 = new Coat("Пальто");
            c1.ShowCare();
            c2.ShowCare();

            Console.WriteLine("\nГотово! Натисніть клавішу...");
            Console.ReadKey();
        }
    }
}