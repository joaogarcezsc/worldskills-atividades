using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenWave.Control.Services
{
    public class SignalOptimizer: ISignalOptimizer
    {
        public PhaseAllocation Optimize(SignalProgram? program, IReadOnlyList<PhaseDemand>? demands)
        {
            double totWastedTime = 0;
            if(program != null && program.Phases != null && program.Phases.Count != 0)
            {
                totWastedTime = program.LostTimePerPhase * program.Phases.Count();
            }
          
            double totDemands = 0;
            if(demands != null && demands.Count != 0)
            {
                foreach (var demand in demands)
                {
                    totDemands += demand.CriticalRatio;
                }
            }

            double idealCicle = 0;
            idealCicle = (1.5 * totWastedTime + 5) / (1 - totDemands);
            if (program != null)
            {
                if (idealCicle < program.MinCycle)
                {
                    idealCicle = program.MinCycle;
                }
                if (idealCicle > program.MaxCycle)
                {
                    idealCicle = program.MaxCycle;
                }
            }

            double disponibleGreen = idealCicle - totWastedTime;

            double k = disponibleGreen / totDemands;
            Dictionary<string, double> tempGreens = new Dictionary<string, double>();

            foreach (var phase in program.Phases)
            {
                bool phaseCount = false;
                double tempGreen = 0;
                string tempIdGrenn = "";
                foreach (var demand in demands)
                {
                    if(phase.ID == demand.PhaseId)
                    {
                        tempGreen = demand.CriticalRatio * k;
                        tempIdGrenn = demand.PhaseId;
                        tempGreens.Add(tempIdGrenn, tempGreen);
                        phaseCount = true;
                        break;
                    }
                }
                if (!phaseCount)
                {
                    tempGreen = 0;
                    tempIdGrenn = phase.ID;
                    tempGreens.Add(tempIdGrenn, tempGreen);
                }
            }

            Dictionary<string, int> tempsGreensInt = new Dictionary<string, int>();
            Dictionary<string, double> tempsGreensDifference = new Dictionary<string, double>();
            int totDivision = 0;
            foreach (var tempGreen in tempGreens)
            {
                int valueInt = (int)Math.Floor(tempGreen.Value);
                totDivision += valueInt;
                tempsGreensInt.Add(tempGreen.Key, valueInt);
                tempsGreensDifference.Add(tempGreen.Key, tempGreen.Value - valueInt);
            }

            var ordenTempsGreenDifference = tempsGreensDifference.OrderByDescending(x => x.Value).ToList();

            int faltant = (int)disponibleGreen - totDivision;

            int contFaltant = 0;

            foreach (var item in ordenTempsGreenDifference)
            {
                if(contFaltant < faltant)
                {
                    tempsGreensInt[item.Key] += 1;
                    contFaltant++;
                }
            }
            
            List<PhaseGreen> greens = new List<PhaseGreen>();

            foreach (var green in tempsGreensInt)
            {
                PhaseGreen phaseGreen = new PhaseGreen(green.Key, green.Value);
                greens.Add(phaseGreen);
            }

            PhaseAllocation allocation = new PhaseAllocation((int)idealCicle, greens);

            return allocation;
        }
    }
}
