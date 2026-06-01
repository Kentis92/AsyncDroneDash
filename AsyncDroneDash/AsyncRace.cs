namespace AsyncDroneDash;

public static class AsyncRace
{
    public static async Task Run()
    {
        DroneModel drone1 = new DroneModel("Alpha", 5, 500);
        DroneModel drone2 = new DroneModel("Bravo", 5, 700);

        Task task1 = FlyDrone(drone1);
        Task task2 = FlyDrone(drone2);

        await Task.WhenAll(task1, task2);

        Console.WriteLine("All drones finished");
    }

    private static async Task FlyDrone(DroneModel drone)
    {
        Console.WriteLine($"{drone.Name} started");

        for (int i = 1; i <= drone.MaxCheckpoints; i++)
        {
            Console.WriteLine($"{drone.Name} checkpoint {i}");
            await Task.Delay(drone.DelayMs);
        }

        Console.WriteLine($"{drone.Name} finished");
    }
}