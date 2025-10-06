using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ElevatorControlSystem.Core;
using ElevatorControlSystem.Core.Models;
using ElevatorControlSystem.Core.Dtos;

namespace ElevatorControlSystem.ConsoleApp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();

            // Start the hosted service (elevators)
            await host.StartAsync();

            var elevatorService = host.Services.GetRequiredService<IElevatorService>();
            var logger = host.Services.GetRequiredService<ILogger<Program>>();

            logger.LogInformation("Elevator Control System Console App Started");
            logger.LogInformation("Building with 10 floors and 4 elevators");
            logger.LogInformation("Each floor transition takes 10 seconds");
            logger.LogInformation("Each stop takes 10 seconds");

            // Display initial state
            DisplayElevatorState(elevatorService);

            // Start the interactive menu
            await RunInteractiveMenu(elevatorService, logger);

            await host.StopAsync();
        }

        static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureServices((context, services) =>
                {
                    // Configure elevator settings
                    services.AddSingleton<ElevatorSettings>(new ElevatorSettings
                    {
                        NumberOfFloors = 10,
                        NumberOfElevators = 4,
                        MaxFloor = 10,
                        MinFloor = 1,
                        TimeOnFloorInSeconds = 10, // 10 seconds stop time
                        TimeToTravelOneFloorInSeconds = 10 // 10 seconds travel time
                    });

                    // Register services
                    services.AddScoped<IElevatorService, ElevatorService>();
                    services.AddHostedService<ElevatorHostedService>();

                    // Add logging
                    services.AddLogging(configure => configure.AddConsole());
                });

        static async Task RunInteractiveMenu(IElevatorService elevatorService, ILogger<Program> logger)
        {
            var random = new Random();

            while (true)
            {
                Console.WriteLine("\n=== Elevator Control System ===");
                Console.WriteLine("1. Call Elevator (External Request)");
                Console.WriteLine("2. Press Button Inside Elevator (Internal Request)");
                Console.WriteLine("3. Show Elevator Status");
                Console.WriteLine("4. Generate Random Requests");
                Console.WriteLine("5. Exit");
                Console.Write("Select option: ");

                var input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        await HandleExternalRequest(elevatorService, logger);
                        break;
                    case "2":
                        await HandleInternalRequest(elevatorService, logger);
                        break;
                    case "3":
                        DisplayElevatorState(elevatorService);
                        break;
                    case "4":
                        await GenerateRandomRequests(elevatorService, logger, random);
                        break;
                    case "5":
                        Console.WriteLine("Exiting...");
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }

                // Small delay to allow elevator movement updates
                await Task.Delay(1000);
            }
        }

        static async Task HandleExternalRequest(IElevatorService elevatorService, ILogger<Program> logger)
        {
            try
            {
                Console.Write("Enter floor (1-10): ");
                if (!int.TryParse(Console.ReadLine(), out int floor) || floor < 1 || floor > 10)
                {
                    Console.WriteLine("Invalid floor. Must be between 1 and 10.");
                    return;
                }

                Console.Write("Enter direction (1=Up, 2=Down): ");
                var directionInput = Console.ReadLine();
                EDirection direction = directionInput == "1" ? EDirection.Up : EDirection.Down;

                logger.LogInformation($"Calling elevator to floor {floor} going {direction}");

                var response = elevatorService.AddExternalRequestAsync(floor, direction);

                if (response.Errors != null && response.Errors.Any())
                {
                    Console.WriteLine($"Error: {string.Join(", ", response.Errors)}");
                }
                else
                {
                    Console.WriteLine($"Success: {response.SuccessMessage}");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error handling external request");
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        static async Task HandleInternalRequest(IElevatorService elevatorService, ILogger<Program> logger)
        {
            try
            {
                Console.Write("Enter elevator ID (1-4): ");
                if (!int.TryParse(Console.ReadLine(), out int elevatorId) || elevatorId < 1 || elevatorId > 4)
                {
                    Console.WriteLine("Invalid elevator ID. Must be between 1 and 4.");
                    return;
                }

                Console.Write("Enter destination floor (1-10): ");
                if (!int.TryParse(Console.ReadLine(), out int floor) || floor < 1 || floor > 10)
                {
                    Console.WriteLine("Invalid floor. Must be between 1 and 10.");
                    return;
                }

                logger.LogInformation($"Internal request: Elevator {elevatorId} to floor {floor}");

                var response = elevatorService.AddInternalRequestAsync(elevatorId, floor);

                if (response.Errors != null && response.Errors.Any())
                {
                    Console.WriteLine($"Error: {string.Join(", ", response.Errors)}");
                }
                else
                {
                    Console.WriteLine($"Success: {response.SuccessMessage}");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error handling internal request");
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        static void DisplayElevatorState(IElevatorService elevatorService)
        {
            var elevators = elevatorService.GetElevatorsDetailsState();

            Console.WriteLine("\n=== Current Elevator Status ===");
            foreach (var elevator in elevators)
            {
                var status = elevator.IsIdle ? "IDLE" : elevator.Direction.ToString().ToUpper();
                Console.WriteLine($"Elevator {elevator.ElevatorId}: Floor {elevator.CurrentFloor}, Status: {status}");
                Console.WriteLine($"  Up Requests: [{string.Join(", ", elevator.UpRequests)}]");
                Console.WriteLine($"  Down Requests: [{string.Join(", ", elevator.DownRequests)}]");
                Console.WriteLine();
            }
        }

        static async Task GenerateRandomRequests(IElevatorService elevatorService, ILogger<Program> logger, Random random)
        {
            Console.Write("How many random requests to generate? ");
            if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
            {
                Console.WriteLine("Invalid count.");
                return;
            }

            logger.LogInformation($"Generating {count} random elevator requests...");

            for (int i = 0; i < count; i++)
            {
                // Randomly choose between external and internal requests
                if (random.Next(2) == 0)
                {
                    // External request
                    var floor = random.Next(1, 11);
                    var direction = random.Next(2) == 0 ? EDirection.Up : EDirection.Down;

                    // Don't allow up requests from top floor or down requests from bottom floor
                    if ((floor == 10 && direction == EDirection.Up) ||
                        (floor == 1 && direction == EDirection.Down))
                    {
                        i--; // Retry this iteration
                        continue;
                    }

                    logger.LogInformation($"Random external request: Floor {floor}, Direction {direction}");
                    var response = elevatorService.AddExternalRequestAsync(floor, direction);

                    if (response.Errors != null && response.Errors.Any())
                    {
                        Console.WriteLine($"Request failed: {string.Join(", ", response.Errors)}");
                    }
                    else
                    {
                        Console.WriteLine($"Request successful: {response.SuccessMessage}");
                    }
                }
                else
                {
                    // Internal request
                    var elevatorId = random.Next(1, 5);
                    var floor = random.Next(1, 11);

                    logger.LogInformation($"Random internal request: Elevator {elevatorId} to floor {floor}");
                    var response = elevatorService.AddInternalRequestAsync(elevatorId, floor);

                    if (response.Errors != null && response.Errors.Any())
                    {
                        Console.WriteLine($"Request failed: {string.Join(", ", response.Errors)}");
                    }
                    else
                    {
                        Console.WriteLine($"Request successful: {response.SuccessMessage}");
                    }
                }

                // Small delay between requests
                await Task.Delay(500);
            }

            Console.WriteLine($"Generated {count} random requests.");
        }
    }
}