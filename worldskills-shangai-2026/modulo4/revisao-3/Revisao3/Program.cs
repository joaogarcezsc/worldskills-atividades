using GreenWave.Control.Contracts;
using Revision.Control.Services;

var tiePhases = new List<Phase>
{
    new("P1", new List<string>(), false, 10, 60),
    new("P2", new List<string>(), false, 10, 60),
    new("P3", new List<string>(), false, 10, 60)
};

var tieProgram = new SignalProgram(
    new List<Movement>(),
    tiePhases,
    4,
    40,
    60,
    new List<Conflict>()
);

var result9 = SignalOptimizer.Optimizer(
    tieProgram,
    new List<PhaseDemand>
    {
        new("P1", 0.20),
        new("P2", 0.20),
        new("P3", 0.20)
    }
);

Console.WriteLine("\nTeste 9 — Empate nos restos");
Console.WriteLine($"Cycle: {result9.CycleLength}");

foreach (var green in result9.Greens)
{
    Console.WriteLine($"{green.PhaseId}: {green.Green}");
}