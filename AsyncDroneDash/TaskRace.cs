namespace AsyncDroneDash;

public static class TaskRace
{
    public static void Run()
    {
        DroneModel drone1 = new DroneModel("Alpha", 5, 500);
        DroneModel drone2 = new DroneModel("Bravo", 5, 700);

        TaskCompletionSource<bool> tcs1 = new TaskCompletionSource<bool>();
        TaskCompletionSource<bool> tcs2 = new TaskCompletionSource<bool>();

        Task.Run(() =>
        {
            try
            {
                Console.WriteLine($"{drone1.Name} started");

                for (int i = 1; i <= drone1.MaxCheckpoints; i++)
                {
                    Console.WriteLine($"{drone1.Name} checkpoint {i}");
                    Thread.Sleep(drone1.DelayMs);
                }

                Console.WriteLine($"{drone1.Name} finished");
                tcs1.SetResult(true);
            }
            catch (Exception ex)
            {
                tcs1.SetException(ex);
            }
        });

        Task.Run(() =>
        {
            try
            {
                Console.WriteLine($"{drone2.Name} started");

                for (int i = 1; i <= drone2.MaxCheckpoints; i++)
                {
                    Console.WriteLine($"{drone2.Name} checkpoint {i}");

                    if (i == 3)
                    {
                        throw new Exception("Bravo motor failure at checkpoint 3");
                    }

                    Thread.Sleep(drone2.DelayMs);
                }

                Console.WriteLine($"{drone2.Name} finished");
                tcs2.SetResult(true);
            }
            catch (Exception ex)
            {
                tcs2.SetException(ex);
            }
        });

        try
        {
            Task.WhenAll(tcs1.Task, tcs2.Task).Wait();
        }
        catch
        {
            if (tcs1.Task.Exception != null)
            {
                Console.WriteLine($"ERROR Alpha: {tcs1.Task.Exception.InnerException?.Message}");
            }

            if (tcs2.Task.Exception != null)
            {
                Console.WriteLine($"ERROR Bravo: {tcs2.Task.Exception.InnerException?.Message}");
            }
        }

        Console.WriteLine("All drones finished");
    }
}