using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TreinoNivel2_SegundaResolucao_.Models;
using TreinoNivel2_SegundaResolucao_.Services;

namespace TreinoNivel2_SegundaResolucao_.Tests
{
    public static class SignalProgramValidationTest
    {
        public static void NullProgramTest()
        {
            Movement m1 = new Movement("m1", TurnType.Left, 540);
            List<Movement> movements = new List<Movement>() { m1 };

            Phase p1 = new Phase("p1", new List<string>() { "m1" }, false, 40, 120, null);
            List<Phase> phases = new List<Phase>() { p1 };

            Conflict conflict = new Conflict("m1", "m2");
            List<Conflict> conflicts = new List<Conflict>() { conflict };

            SignalProgram program = new SignalProgram(movements, phases, conflicts, 10, 40, 120);

            ValidateResult result = SignalProgramValidator.Validate(null);

            if(result.IsValid == false && result.Issues.Contains("empty-program"))
            {
                Console.WriteLine("TEST PASSED");
            }
            else
            {
                Console.WriteLine("TEST FALIED");
            }
        }

        public static void UnknowMovementTest()
        {
            Movement m1 = new Movement("m1", TurnType.Left, 540);
            List<Movement> movements = new List<Movement>() { m1 };

            Phase p1 = new Phase("p1", new List<string>() { "m1", "m2" }, false, 40, 120, null);
            List<Phase> phases = new List<Phase>() { p1 };

            Conflict conflict = new Conflict("m1", "m2");
            List<Conflict> conflicts = new List<Conflict>() { conflict };

            SignalProgram program = new SignalProgram(movements, phases, conflicts, 10, 40, 120);

            ValidateResult result = SignalProgramValidator.Validate(program);

            if (result.IsValid == false && result.Issues.Contains("unknown-movement"))
            {
                Console.WriteLine("TEST PASSED");
            }
            else
            {
                Console.WriteLine("TEST FALIED");
            }
        }

        public static void ConflictMovementsTest()
        {
            Movement m1 = new Movement("m1", TurnType.Left, 540);
            Movement m2 = new Movement("m2", TurnType.Left, 560);
            List<Movement> movements = new List<Movement>() { m1, m2 };

            Phase p1 = new Phase("p1", new List<string>() { "m1", "m2" }, false, 40, 120, null);
            List<Phase> phases = new List<Phase>() { p1 };

            Conflict conflict = new Conflict("m1", "m2");
            List<Conflict> conflicts = new List<Conflict>() { conflict };

            SignalProgram program = new SignalProgram(movements, phases, conflicts, 10, 40, 120);

            ValidateResult result = SignalProgramValidator.Validate(program);

            if (result.IsValid == false && result.Issues.Contains("conflicting-movements"))
            {
                Console.WriteLine("TEST PASSED");
            }
            else
            {
                Console.WriteLine("TEST FALIED");
            }
        }

        public static void InvalidGreenBoundsTest()
        {
            Movement m1 = new Movement("m1", TurnType.Left, 540);
            Movement m2 = new Movement("m2", TurnType.Left, 560);
            List<Movement> movements = new List<Movement>() { m1, m2 };

            Phase p1 = new Phase("p1", new List<string>() { "m1", "m2" }, false, 40, 120, null);
            List<Phase> phases = new List<Phase>() { p1 };

            List<Conflict> conflicts = new List<Conflict>() { };

            SignalProgram program = new SignalProgram(movements, phases, conflicts, 10, 0, 120);

            ValidateResult result = SignalProgramValidator.Validate(program);

            if (result.IsValid == false && result.Issues.Contains("invalid-green-bounds"))
            {
                Console.WriteLine("TEST PASSED");
            }
            else
            {
                Console.WriteLine("TEST FALIED");
            }
        }

        public static void InvalidCycleBoundsTest()
        {
            Movement m1 = new Movement("m1", TurnType.Left, 540);
            Movement m2 = new Movement("m2", TurnType.Left, 560);
            List<Movement> movements = new List<Movement>() { m1, m2 };

            Phase p1 = new Phase("p1", new List<string>() { "m1", "m2" }, false, 40, 0, null);
            List<Phase> phases = new List<Phase>() { p1 };

            List<Conflict> conflicts = new List<Conflict>() { };

            SignalProgram program = new SignalProgram(movements, phases, conflicts, 10, 40, 120);

            ValidateResult result = SignalProgramValidator.Validate(program);

            if (result.IsValid == false && result.Issues.Contains("invalid-cycle-bounds"))
            {
                Console.WriteLine("TEST PASSED");
            }
            else
            {
                Console.WriteLine("TEST FALIED");
            }
        }

        public static void MissingPedestrianWalkTest()
        {
            Movement m1 = new Movement("m1", TurnType.Left, 540);
            Movement m2 = new Movement("m2", TurnType.Left, 560);
            List<Movement> movements = new List<Movement>() { m1, m2 };

            Phase p1 = new Phase("p1", new List<string>() { "m1", "m2" }, true, 40, 120, 0);
            List<Phase> phases = new List<Phase>() { p1 };

            List<Conflict> conflicts = new List<Conflict>() { };

            SignalProgram program = new SignalProgram(movements, phases, conflicts, 10, 40, 120);

            ValidateResult result = SignalProgramValidator.Validate(program);

            if (result.IsValid == false && result.Issues.Contains("missing-pedestrian-walk"))
            {
                Console.WriteLine("TEST PASSED");
            }
            else
            {
                Console.WriteLine("TEST FALIED");
            }
        }
    }
}
