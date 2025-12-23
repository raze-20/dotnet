Console.WriteLine("What is your name?");
var name = Console.ReadLine();
Console.WriteLine($"Hello, {name}! Welcome to your first console application.");

while (true)
{
    Console.WriteLine("\nChoose an option:");
    Console.WriteLine("1. Print current date and time");
    Console.WriteLine("2. Tell a joke");
    Console.WriteLine("3. Exit");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.WriteLine($"The current date and time is: {DateTime.Now}");
            break;
        case "2":
            Console.WriteLine("Why don't scientists trust atoms?");
            Console.WriteLine("Because they make up everything!");
            break;
        case "3":
            Console.WriteLine("Goodbye!");
            return;
        default:
            Console.WriteLine("Invalid choice. Please try again.");
            break;
    }
}