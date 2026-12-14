using System;
using System.Collections.Generic;

namespace Lab1.Models;

public class Client : Person, IEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string CarModel { get; set; }
    public string PlateNumber { get; set; }
    public List<Service> OrderedServices { get; } = new();

    public Client(string firstName, string lastName, string phone,
                  string carModel, string plateNumber)
        : base(firstName, lastName, phone)
    {
        CarModel = carModel;
        PlateNumber = plateNumber;
    }

    public decimal TotalSpent()
    {
        decimal sum = 0;
        foreach (var s in OrderedServices) sum += s.Price;
        return sum;
    }

    public override string GetInfo()
        => base.GetInfo() +
           $", авто: {CarModel} ({PlateNumber}), замовлень: {OrderedServices.Count}, " +
           $"витрачено: {TotalSpent()} грн";

    // ЛАБОРАТОРНАЯ 2: Метод для генерации случайного объекта
    public static Client CreateNew()
    {
        var random = Random.Shared;
        return new Client(
            $"Ім'я_{random.Next(1, 1000)}",
            $"Прізвище_{random.Next(1, 1000)}",
            $"+380{random.Next(10000000, 99999999)}",
            $"Модель-{random.Next(1, 100)}",
            $"AA {random.Next(1000, 9999)} BB"
        );
    }
}