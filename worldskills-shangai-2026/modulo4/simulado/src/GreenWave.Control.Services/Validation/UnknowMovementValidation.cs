using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenWave.Control.Services.Validation
{
    public static class UnknowMovementValidation
    {
        public static bool Validate(SignalProgram program)
        {
            bool isValid = true;

            foreach (var phase in program.Phases)
            {
                foreach (var phaseMovement in phase.MovementIds)
                {
                    bool found = false;
                    foreach (var validMovement in program.Movements)
                    {
                        if(validMovement.ID == phaseMovement)
                        {
                            found = true;
                            break;
                        }
                    }
                    if (!found)
                    {
                        isValid = false;
                        break;
                    }
                }
                if (!isValid)
                {
                    break;
                }
            }

            return isValid;
        }
    }
}
