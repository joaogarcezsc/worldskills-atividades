using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenWave.Control.Services.Validation
{
    public static class ConflictingMovementsValidation
    {
        public static bool Validate(SignalProgram program)
        {
            bool isValide = true;

            foreach (var phase in program.Phases)
            {
                bool ca = false;
                bool cb = false;
                foreach (var phaseMovement in phase.MovementIds)
                {
                    foreach (var conflictPar in program.Conflicts)
                    {
                       if(phaseMovement == conflictPar.MovementA)
                        {
                            ca = true;
                        }
                        if (phaseMovement == conflictPar.MovementB)
                        {
                            cb = true;
                        }
                    }
                }
                if(!ca && !cb)
                {
                    isValide = false;
                    break;
                }
            }

            return isValide;
        }
    }
}
