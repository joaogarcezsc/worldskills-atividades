using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Revision.Control.Services
{
    public static class DemandCalculator
    {
        public static IReadOnlyList<PhaseDemand> Calculate(SignalProgram program, IReadOnlyList<DetectorFrame> frames)
        {
            var demands = new List<PhaseDemand>();

            foreach (var phase in program.Phases)
            {
                if(phase.MovementIds.Count > 0)
                {
                    var movementsMed = new Dictionary<string, double>();

                    foreach (var phaseMovement in phase.MovementIds)
                    {
                        if (frames != null && frames.Count > 0)
                        {
                            var movementCount = 0;
                            var movementSum = 0;
                            foreach (var frame in frames)
                            {
                                foreach (var frameMovement in frame.ArrivalsByMovement)
                                {
                                    if (frameMovement.Key == phaseMovement)
                                    {
                                        movementCount++;
                                        movementSum += frameMovement.Value;
                                    }
                                }
                            }
                            if (movementCount <= 0)
                            {
                                movementsMed.Add(phaseMovement, 0);
                            }
                            else
                            {
                                movementsMed.Add(phaseMovement, (double)movementSum / movementCount);
                            }
                        }
                        else
                        {
                            movementsMed.Add(phaseMovement, 0);
                        }
                    }

                    var movementProp = new Dictionary<string, double>();

                    foreach (var movement in movementsMed)
                    {
                        foreach (var movementProgram in program.Movements)
                        {
                            if (movement.Key == movementProgram.ID)
                            {
                                if (movementProgram.SaturationFlow > 0)
                                {
                                    movementProp.Add(movement.Key, Math.Round(movement.Value / movementProgram.SaturationFlow, 4, MidpointRounding.AwayFromZero));
                                }
                                else
                                {
                                    movementProp.Add(movement.Key, 0);
                                }
                            }
                        }
                    }

                    double maxProp = 0;
                    foreach (var proportion in movementProp)
                    {
                        if (proportion.Value > maxProp)
                        {
                            maxProp = proportion.Value;
                        }
                    }

                    var demand = new PhaseDemand(phase.ID, maxProp);
                    demands.Add(demand);
                }
                else
                {
                    var demand = new PhaseDemand(phase.ID, 0);
                    demands.Add(demand);
                }
            }

            return demands;
        }
    }
}
