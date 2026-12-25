using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TreinoNivel2_SegundaResolucao_.Models;

namespace TreinoNivel2_SegundaResolucao_.Services.Validation
{
    public static class UnknowMovementValidation
    {
        public static bool Validator(SignalProgram program)
        {
            bool IsValid = false;

            foreach (var phase in program.Phases)
            {
                foreach (var phaseMovement in phase.MovementIds)
                {
                    foreach (var movement in program.Movements)
                    {
                        if (movement.Id == phaseMovement)
                        {
                            IsValid = true;
                            break;
                        }
                    }
                    if (IsValid == false)
                    {
                        break;
                    }
                }
                if (IsValid == false)
                {
                    break;
                }
            }
            return IsValid;
        }
    }
}
