using System;

namespace SmartHomeSystem
{

    abstract class SmartHomeSystem
    {
        protected string title; //название устройства
        protected double basePower; //базовая мощность устройства в кВт/ч
        protected double workHoursPerDay; //часы работы в день
        public string currentMode;//режим работы
        public SmartHomeSystem()
        {
            Console.WriteLine("\n---Умное устройство. Сработал конструктор---");
        }
        public void ChangeMode(string newMode)//метод изменения режима работы
        {
            currentMode = newMode;
            Console.WriteLine($"\n[Переключение режима] {title} переведен в режим: {newMode}");
            PrintInfo();
        }
        protected abstract double CalculateMonthlyConsumption();//абстракт. метод расчета потреб. за месяц
        protected void PrintInfo()
        {
            Console.WriteLine($"Название умного устройства: {title}, " +
                $"\nБазовая мощность: {basePower} кВт/ч, "+
                $"\nРежим работы: {currentMode}, " +
                $"\nВремя работы:{workHoursPerDay} ч/день, " +
                $"\nПотребление за месяц: {CalculateMonthlyConsumption()} кВт/ч.");
        }
    }
    class Conditioner : SmartHomeSystem//наследник 1
    {
        public Conditioner()
        {
            base.title = "Кондиционер";
            base.basePower = 1.5;
            base.workHoursPerDay = 8;
            base.currentMode = "Стандарт";
            base.PrintInfo();
        }
        protected override double CalculateMonthlyConsumption()//реализация абстрактного метода
        {
            double multiplier = 1;
            if (currentMode == "Эко")
                multiplier = 0.6;
            else if (currentMode == "Турбо")
                multiplier = 1.4;
            return basePower * multiplier * workHoursPerDay * 30;
        }
    }
    class VacuumCleaner : SmartHomeSystem//наследник 2
    {
        public VacuumCleaner()
        {
            base.title = "Робот-пылесос";
            base.basePower = 0.4;
            base.workHoursPerDay = 2;
            base.currentMode = "Стандарт";
            base.PrintInfo();
        }
        protected override double CalculateMonthlyConsumption()
        {
            double multiplier = 1;
            if (currentMode == "Эко")
                multiplier = 0.5;
            else if (currentMode == "Турбо")
                multiplier = 1.5;
            return basePower * multiplier * workHoursPerDay * 30;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();
            Console.WriteLine("---Инициализация устройств---");
            Conditioner con = new Conditioner();
            VacuumCleaner vac = new VacuumCleaner();

            Console.WriteLine("\n---Динамическая смена режима---");
            con.ChangeMode("Эко");
            vac.ChangeMode("Турбо");
            Console.ReadKey();
        }
    }
}
