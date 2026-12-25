using TreinoNivel2_SegundaResolucao_.Models;
using TreinoNivel2_SegundaResolucao_.Services;
using TreinoNivel2_SegundaResolucao_.Tests;

Movement m1 = new Movement("m1", TurnType.Througth, 1800);
Movement m2 = new Movement("m2", TurnType.Left, 1900);
Movement m3 = new Movement("m3", TurnType.Right, 1500);
Movement m4 = new Movement("m4", TurnType.Througth, 2000);
Movement m5 = new Movement("m5", TurnType.Left, 1600);
List<Movement> movements = new List<Movement>() { m1, m2, m3, m4, m5 };

Phase p1 = new Phase("p1", new List<string>() { "m1", "m2" }, false, 40, 120, 4);
Phase p2 = new Phase("p2", new List<string>() { "m3", "m4" }, false, 40, 120, 4);
Phase p3 = new Phase("p3", new List<string>() { "m5"}, false, 40, 120, 4);
List<Phase> phases = new List<Phase>() { p1, p2, p3 };

Conflict c1 = new Conflict("m1", "m3");
Conflict c2 = new Conflict("m2", "m4");
List<Conflict> conflicts = new List<Conflict>() { };

SignalProgram program = new SignalProgram(movements, phases, conflicts, 10, 40, 120);

DetectorFrame f1 = new DetectorFrame(1, new Dictionary<string, int>() { ["m1"]= 540, ["m2"]= 300, ["m3"]= 450});
DetectorFrame f2 = new DetectorFrame(2, new Dictionary<string, int>() { ["m1"] = 600, ["m3"] = 500, ["m4"] = 800 });
DetectorFrame f3 = new DetectorFrame(3, new Dictionary<string, int>() { ["m2"] = 320, ["m4"] = 900, ["m5"] = 400 });
DetectorFrame f4 = new DetectorFrame(4, new Dictionary<string, int>() { ["m1"] = 570, ["m2"] = 330, ["m5"] = 500 });

List<DetectorFrame> framesList = new List<DetectorFrame>() { f1, f2, f3, f4 };

ValidateResult result = SignalProgramValidator.Validate(null);

if (result.IsValid != false)
{
    IReadOnlyList<PhaseDemand> demandas = DemandCalculator.Calculate(program, framesList);
    foreach (var demanda in demandas)
    {
        Console.WriteLine($"Demanda [{demanda.PhaseId}]: {demanda.CriticalRadio.ToString("F4")}");
    }
}
else
{
    foreach (var issue in result.Issues)
    {
        if (issue != null)
        {
            Console.WriteLine(issue);
        }
    }

}

SignalProgramValidationTest.UnknowMovementTest();
SignalProgramValidationTest.ConflictMovementsTest();
SignalProgramValidationTest.InvalidGreenBoundsTest();
SignalProgramValidationTest.MissingPedestrianWalkTest();