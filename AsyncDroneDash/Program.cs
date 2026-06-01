using AsyncDroneDash;

bool running = true;

while (running)
{
    Console.Clear();
    Console.WriteLine("=== Async Drone Dash ===");
    Console.WriteLine("1 - Part A (Thread Race)");
    Console.WriteLine("2 - Part B (Task + TCS)");
    Console.WriteLine("3 - Part C (Async/Await)");
    Console.WriteLine("0 - Exit");
    Console.Write("Choice: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            ThreadRace.Run();
            break;

        case "2":
            TaskRace.Run();
            break;

        case "3":
            await AsyncRace.Run();
            break;

        case "0":
            running = false;
            break;

        default:
            Console.WriteLine("Invalid choice.");
            break;
    }

    if (running)
    {
        Console.WriteLine();
        Console.WriteLine("Press any key...");
        Console.ReadKey();
    }
}