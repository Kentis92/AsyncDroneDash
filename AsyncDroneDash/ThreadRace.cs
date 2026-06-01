namespace AsyncDroneDash;

public static class ThreadRace
{
    public static void Run()
    {
        DroneModel drone1 = new DroneModel("Alpha", 5, 500);
        DroneModel drone2 = new DroneModel("Bravo", 5, 700);

        Thread thread1 = new Thread(() =>
        {
            Console.WriteLine($"{drone1.Name} started");

            for (int i = 1; i <= drone1.MaxCheckpoints; i++)
            {
                Console.WriteLine($"{drone1.Name} checkpoint {i}");
                Thread.Sleep(drone1.DelayMs);
            }

            Console.WriteLine($"{drone1.Name} finished");
        });

        Thread thread2 = new Thread(() =>
        {
            Console.WriteLine($"{drone2.Name} started");

            for (int i = 1; i <= drone2.MaxCheckpoints; i++)
            {
                Console.WriteLine($"{drone2.Name} checkpoint {i}");
                Thread.Sleep(drone2.DelayMs);
            }

            Console.WriteLine($"{drone2.Name} finished");
        });

        thread1.Start();
        thread2.Start();

        thread1.Join();
        thread2.Join();

        Console.WriteLine("All drones finished");
    }
}