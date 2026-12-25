using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TreinoNivel2_SegundaResolucao_.Models;

namespace TreinoNivel2_SegundaResolucao_.Services
{
    public static class DemandCalculator
    {
        public static IReadOnlyList<PhaseDemand> Calculate(SignalProgram? program, IReadOnlyList<DetectorFrame>? frames)
        {
            List<PhaseDemand> demands = new List<PhaseDemand>();

            if(program != null)
            {
                foreach (var programPhase in program.Phases)
                {
                    List<Movement> movementsPhase = new List<Movement>() { };
                    foreach (var movementPhaseMovements in programPhase.MovementIds)
                    {
                        foreach (var programMovement in program.Movements)
                        {
                            if (programMovement.Id == movementPhaseMovements)
                            {
                                movementsPhase.Add(programMovement);
                            }
                        }
                    }

                    Dictionary<string, double> movementsPhaseMed = new Dictionary<string, double>() { };
                    foreach (var movementPhase in movementsPhase)
                    {
                        if(frames != null)
                        {
                            int totalMovemnt = 0;
                            int contMovement = 0;
                            foreach (var frame in frames)
                            {
                                if (frame.ArrivalsByMovement.ContainsKey(movementPhase.Id)){
                                    totalMovemnt += frame.ArrivalsByMovement[movementPhase.Id];
                                    contMovement++;
                                }
                            }
                            if(contMovement != 0)
                            {
                                movementsPhaseMed.Add(movementPhase.Id, (double)totalMovemnt / contMovement);
                            }
                            else
                            {
                                movementsPhaseMed.Add(movementPhase.Id, 0);
                            }
                        }
                        else
                        {
                            movementsPhaseMed.Add(movementPhase.Id, 0);
                        }
                    }

                    Dictionary<string, double> movementsPhaseProp = new Dictionary<string, double>() { };

                    foreach (var movementPhase in movementsPhase)
                    {
                        if (!movementsPhaseProp.ContainsKey(movementPhase.Id))
                        {
                            double prop = (double)movementsPhaseMed[movementPhase.Id] / movementPhase.SaturationFlow;
                            movementsPhaseProp.Add(movementPhase.Id, prop);
                        }
                    }

                    double criticalPosition = 0;
                    foreach (var movementprop in movementsPhaseProp)
                    {
                        if(movementprop.Value > criticalPosition)
                        {
                            criticalPosition = movementprop.Value;
                        }
                    }
                    PhaseDemand demand = new PhaseDemand(programPhase.Id, Math.Round(criticalPosition, 4, MidpointRounding.AwayFromZero));
                    demands.Add(demand);
                }
            }

            return demands;
        }
    }
}
