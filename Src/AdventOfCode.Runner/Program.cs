using System.Net;
using AdventOfCode.Common;
using AdventOfCode.Common.InputReaders;
using AdventOfCode.Runner;
using AdventOfCode.Year2026;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHttpClient(
    "AdventOfCode",
    client => {
        client.BaseAddress = new Uri("https://adventofcode.com");
        client.DefaultRequestHeaders.UserAgent.ParseAdd(
            "AdventOfCode/1.0"
        );
    }
).ConfigurePrimaryHttpMessageHandler(_ => {
        var cookies = new CookieContainer();

        cookies.Add(
            new Uri("https://adventofcode.com"),
            new Cookie("session", builder.Configuration["AdventOfCode:Session"]!)
        );

        return new HttpClientHandler {
            CookieContainer = cookies
        };
    }
);

builder.Services.AddSingleton<IInputReader, AoCInputReader>();
builder.Services.AddSingleton<DaySolversFactory>();
builder.Services.AddSingleton<DaySolversFactory>(sp => new DaySolversFactory(sp, typeof(Day01Solver).Assembly));

(int year, int day, int part, bool useStopwatch) = GetArguments(args);

ServiceProvider provider = builder.Services.BuildServiceProvider();
var factory = provider.GetRequiredService<DaySolversFactory>();
DaySolver solver = factory.CreateDaySolver(year, day);

if (part is 1 or 0) {
    Console.WriteLine(!useStopwatch
        ? $"Part 1: {await solver.Part1()}"
        : $"Part 1: {await solver.MeasurePartPerformance(1, out TimeSpan part1Time)} | Execution time: {part1Time.TotalMilliseconds} ms");
}

if (part is 2 or 0) {
    Console.WriteLine(!useStopwatch
        ? $"Part 2: {await solver.Part2()}"
        : $"Part 2: {await solver.MeasurePartPerformance(2, out TimeSpan part2Time)} | Execution time: {part2Time.TotalMilliseconds} ms");
}

return;

static (int Year, int Day, int Part, bool UseStopwatch) GetArguments(string[] args) {
    int year = -1, day = -1, part = -1;
    bool useStopwatch = args.Length > 3 && bool.TryParse(args[3], out bool stopwatch) && stopwatch;

    while (year is < 2015 or > 2100) {
        if (args.Length > 0 && int.TryParse(args[0], out year))
            break;

        Console.Write("Enter [year]-[day]-(part) (useStopwatch): ");
        string[] values = (Console.ReadLine() ?? "").Split(['-', ' '], StringSplitOptions.RemoveEmptyEntries);

        int.TryParse(values.ElementAtOrDefault(0), out year);
        int.TryParse(values.ElementAtOrDefault(1), out day);
        int.TryParse(values.ElementAtOrDefault(2), out part);

        if (values.Length > 3 && bool.TryParse(values[3], out bool parsed))
            useStopwatch = parsed;
    }

    while (day is < 1 or > 25) {
        if (args.Length > 1 && int.TryParse(args[1], out day))
            break;

        Console.Write("Enter [day]-(part) (useStopwatch): ");
        string[] values = (Console.ReadLine() ?? "").Split(['-', ' '], StringSplitOptions.RemoveEmptyEntries);

        int.TryParse(values.ElementAtOrDefault(0), out day);
        int.TryParse(values.ElementAtOrDefault(1), out part);

        if (values.Length > 2 && bool.TryParse(values[2], out bool parsed))
            useStopwatch = parsed;
    }

    if (part is >= 1 and <= 2)
        return (year, day, part, useStopwatch);
    
    if (args.Length <= 2 || !int.TryParse(args[2], out part) || part is < 1 or > 2)
        part = 0;

    return (year, day, part, useStopwatch);
}