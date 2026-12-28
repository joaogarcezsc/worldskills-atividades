using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Revision.Control.Services
{
    public static class SignalOptimizer
    {
        public static PhaseAllocation Optimizer(SignalProgram program, IReadOnlyList<PhaseDemand>? demands)
        {
            var cycleGreens = 0;
            var greens = new List<PhaseGreen>();

            if (program.Phases.Count > 0)
            {
                var wastedTime = program.Phases.Count * program.LostTimePerPhase;
                var demandsTime = 0.0;

                if (demands != null)
                {
                    foreach (var demand in demands)
                    {
                        demandsTime += demand.CriticalRatio;
                    }
                }

                demandsTime = Math.Round(demandsTime, 4, MidpointRounding.AwayFromZero);

                var idealCyle = Math.Round((1.5 * wastedTime + 5) / (1 - demandsTime), MidpointRounding.AwayFromZero);
                if (demandsTime >= 1)
                {
                    idealCyle = program.MaxCycle;
                }
                else
                {
                    if (idealCyle < program.MinCycle)
                    {
                        idealCyle = program.MinCycle;
                    }
                    if (idealCyle > program.MaxCycle)
                    {
                        idealCyle = program.MaxCycle;
                    }
                }

                var disponibleGreen = idealCyle - wastedTime;

                var tempDistribution = new Dictionary<string, double>();

                if (demandsTime != 0)
                {
                    var constant = disponibleGreen / demandsTime;

                    foreach (var phase in program.Phases)
                    {
                        var demand = demands.FirstOrDefault(d => d.PhaseId == phase.ID);

                        if (demand != null)
                        {
                            tempDistribution.Add(phase.ID, demand.CriticalRatio * constant);
                        }
                        else
                        {
                            tempDistribution.Add(phase.ID, 0);
                        }

                    }
                }
                else
                {
                    var constant = (double)disponibleGreen / program.Phases.Count;

                    foreach (var phase in program.Phases)
                    {
                        tempDistribution.Add(phase.ID, constant);
                    }
                }

                var intDistribution = new Dictionary<string, int>();
                var restDistribution = new Dictionary<string, double>();

                foreach (var distribution in tempDistribution)
                {
                    var intD = (int)Math.Floor(distribution.Value);
                    var restD = distribution.Value - intD;

                    intDistribution.Add(distribution.Key, intD);
                    restDistribution.Add(distribution.Key, restD);

                }

                var ordenDistribution = restDistribution.OrderByDescending(x => x.Value).ToList();

                var timeInt = 0;
                foreach (var distribution in intDistribution)
                {
                    timeInt += distribution.Value;
                }
                var faltantTime = disponibleGreen - timeInt;

                foreach (var distribution in ordenDistribution)
                {
                    if (faltantTime > 0)
                    {
                        intDistribution[distribution.Key]++;
                        faltantTime--;
                    }
                }

                foreach (var distrbution in intDistribution)
                {
                    foreach (var phase in program.Phases)
                    {
                        if (phase.ID == distrbution.Key)
                        {
                            if (distrbution.Value < phase.MinGreen)
                            {
                                intDistribution[distrbution.Key] = phase.MinGreen;
                            }
                            if (distrbution.Value > phase.MaxGreen)
                            {
                                intDistribution[distrbution.Key] = phase.MaxGreen;
                            }
                        }
                    }
                }

                foreach (var distribution in intDistribution)
                {
                    cycleGreens += distribution.Value + program.LostTimePerPhase;
                    var green = new PhaseGreen(distribution.Key, distribution.Value);
                    greens.Add(green);
                }

            }

            return new PhaseAllocation(cycleGreens, greens);

        }
    }
}
