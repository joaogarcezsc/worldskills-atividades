using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenWave.Control.Services
{
    public class DemandCalculator: IDemandCalculator
    {
        public IReadOnlyList<PhaseDemand> Calculate(SignalProgram program, IReadOnlyList<DetectorFrame> frames)
        {
            List<PhaseDemand> demands = new List<PhaseDemand>() { };

            if(program != null)
            {
                foreach (var phase in program.Phases)
                {
                    List<Movement> movementsPhase = new List<Movement>() { };
                    foreach (var phaseMovement in phase.MovementIds)
                    {
                        foreach (var programMovement in program.Movements)
                        {
                            if (programMovement.ID == phaseMovement)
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
                            int totalMovement = 0;
                            int contMovement = 0;
                            foreach (var frame in frames)
                            {
                                if (frame.ArrivalsByMovement.ContainsKey(movementPhase.ID))
                                {
                                    totalMovement += frame.ArrivalsByMovement[movementPhase.ID];
                                    contMovement++;
                                }
                            }
                            if(contMovement != 0)
                            {
                                movementsPhaseMed.Add(movementPhase.ID, (double)totalMovement / contMovement);
                            }
                            else
                            {
                                movementsPhaseMed.Add(movementPhase.ID, 0);
                            }
                        }
                        else
                        {
                            movementsPhaseMed.Add(movementPhase.ID, 0);
                        }
                    }

                    Dictionary<string, double> movementsPhaseProp = new Dictionary<string, double>() { };
                    foreach (var movementPhase in movementsPhase)
                    {
                        if(!movementsPhaseProp.ContainsKey(movementPhase.ID))
                        {
                            movementsPhaseProp.Add(movementPhase.ID, (double)movementsPhaseMed[movementPhase.ID] / movementPhase.SaturationFlow);
                        }
                    }

                    double criticalPosition = 0;
                    foreach (var movementProp in movementsPhaseProp)
                    {
                        if(movementProp.Value > criticalPosition)
                        {
                            criticalPosition = movementProp.Value;
                        }
                    }
                    PhaseDemand demand = new PhaseDemand(phase.ID, Math.Round(criticalPosition, 4, MidpointRounding.AwayFromZero));
                    demands.Add(demand);
                }               
            }

            return demands;
        }
    }
}
