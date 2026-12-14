using System;
using System.Linq;
using System.Threading.Tasks;
using Lab1.Models;
using Lab1.Services;

class Program
{
    static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var studio = new DetailingStudio("DetailPro");
        var wash = new CarWash(450m, 40, isContactless: true, withInteriorCleaning: false);
        var polish = new Polishing(3500m, 180, "середнє", withWaxProtection: true);

        studio.AddService(wash);
        studio.AddService(polish);

        // 1. Инициализация CRUD-сервиса
        string filePath = "clients_data.json";
        var clientService = new CrudServiceAsync<Client>(filePath);

        Console.WriteLine("=== Багатопотокова генерація 1000 клієнтів (Parallel.For) ===");

        // 2. Многопоточная генерация 1000 объектов с помощью Parallel.For
        Parallel.For(0, 1000, i =>
        {
            var newClient = Client.CreateNew();

            // Начисляем случайные услуги для расчетов
            if (i % 2 == 0) newClient.OrderedServices.Add(wash);
            if (i % 3 == 0) newClient.OrderedServices.Add(polish);

            // Синхронный вызов внутри Parallel для проверки SemaphoreSlim
            clientService.CreateAsync(newClient).GetAwaiter().GetResult();
        });

        // Сохранение в файл
        await clientService.SaveAsync();
        Console.WriteLine($"Дані успішно збережені у файл: {filePath}\n");

        // 3. Анализ сгенерированных данных через LINQ
        var allClients = await clientService.ReadAllAsync();

        // Выбираем только клиентов с заказами, чтобы статистика была корректной
        var activeClients = allClients.Where(c => c.TotalSpent() > 0).ToList();

        var minSpent = activeClients.Min(c => c.TotalSpent());
        var maxSpent = activeClients.Max(c => c.TotalSpent());
        var avgSpent = activeClients.Average(c => c.TotalSpent());

        Console.WriteLine("=== Статистика по витратах клієнтів (LINQ) ===");
        Console.WriteLine($"Мін. чек клієнта: {minSpent:C2}");
        Console.WriteLine($"Макс. чек клієнта: {maxSpent:C2}");
        Console.WriteLine($"Середній чек клієнта: {avgSpent:C2}\n");

        // 4. Пагинация
        Console.WriteLine("=== Демонстрація пагінації (Сторінка 2, 5 елементів) ===");
        var pagedClients = await clientService.ReadAllAsync(2, 5);
        foreach (var c in pagedClients)
        {
            Console.WriteLine(c.GetInfo());
        }

        // 5. Демонстрация примитивов синхронизации
        SyncPrimitivesDemo.RunDemo();
    }
}