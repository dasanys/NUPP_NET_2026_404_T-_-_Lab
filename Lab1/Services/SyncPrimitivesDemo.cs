using System;
using System.Threading;
using System.Threading.Tasks;

namespace Lab1.Services;

public static class SyncPrimitivesDemo
{
    private static readonly object _lockObject = new object();
    private static readonly Semaphore _semaphore = new Semaphore(2, 2);
    private static readonly AutoResetEvent _autoResetEvent = new AutoResetEvent(false);

    public static void RunDemo()
    {
        Console.WriteLine("\n=== Демонстрація примітивів синхронізації ===");

        Task.Run(() = > LockMethod("Майстер Андрій"));
        Task.Run(() = > LockMethod("Майстер Максим"));

        for (int i = 1; i <= 3; i++)
        {
            int carNum = i;
            Task.Run(() = > SemaphoreMethod(carNum));
        }

        Task.Run(() = >
        {
            Console.WriteLine("[AutoResetEvent] Бокс мийки зайнятий, очікування...");
            _autoResetEvent.WaitOne();
            Console.WriteLine("[AutoResetEvent] Бокс вільний! Заганяємо авто.");
        });

        Thread.Sleep(1000);
        Console.WriteLine("[AutoResetEvent] Автомобіль виїхав, звільняємо бокс...");
        _autoResetEvent.Set();

        Thread.Sleep(2000);
    }

    private static void LockMethod(string name)
    {
        lock(_lockObject)
        {
            Console.WriteLine($"[Lock] {name} працює на складі хімії (критична секція).");
            Thread.Sleep(500);
            Console.WriteLine($"[Lock] {name} вийшов зі складу.");
        }
    }

    private static void SemaphoreMethod(int id)
    {
        Console.WriteLine($"[Semaphore] Авто {id} очікує заїзду на полірування (макс 2 місця)...");
        _semaphore.WaitOne();
        Console.WriteLine($"[Semaphore] Авто {id} заїхало на полірування.");
        Thread.Sleep(500);
        Console.WriteLine($"[Semaphore] Авто {id} виїхало.");
        _semaphore.Release();
    }
}