using System.Reflection;
using AdventOfCode.Common;
using Microsoft.Extensions.DependencyInjection;

namespace AdventOfCode.Runner;

public class DaySolversFactory {
    private readonly Dictionary<(int Year, int Day), DaySolver> _solvers = new();
    
    public DaySolversFactory(IServiceProvider serviceProvider, params Assembly[] assemblies) {
        foreach (Assembly assembly in assemblies) {
            IEnumerable<Type> types = assembly.GetTypes()
                .Where(t => t is { IsClass: true, IsAbstract: false })
                .Where(t => typeof(DaySolver).IsAssignableFrom(t));

            foreach (Type solverType in types) {
                if (ActivatorUtilities.CreateInstance(serviceProvider, solverType) is not DaySolver solver)
                    continue;

                (int Year, int Day) key = (solver.year, solver.day);
                
                if (!_solvers.TryAdd(key, solver))
                    throw new InvalidOperationException($"Duplicate solver for {solver.year}, day {solver.day}");
            }
        }
    }

    public DaySolver CreateDaySolver(int year, int day) {
        (int year, int day) date = (year, day);
        
        if (!_solvers.TryGetValue(date, out DaySolver? solver))
            throw new InvalidOperationException($"No solver found for {year}, day {day}");

        return solver;
    }
}