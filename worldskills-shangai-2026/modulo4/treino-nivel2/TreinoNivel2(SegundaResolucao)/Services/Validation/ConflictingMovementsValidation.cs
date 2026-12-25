using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TreinoNivel2_SegundaResolucao_.Models;

namespace TreinoNivel2_SegundaResolucao_.Services.Validation
{
    public static class ConflictingMovementsValidation
    {
        public static bool Validator(SignalProgram program)
        {
            bool isValid = true;

            if(program.Conflicts != null && program.Conflicts.Count > 0)
            {
                foreach (var phase in program.Phases)
                {
                    foreach (var conflict in program.Conflicts)
                    {
                        bool ma = false;
                        bool mb = false;
                        foreach (var phaseMovement in phase.MovementIds)
                        {
                            if (phaseMovement == conflict.MovementA)
                            {
                                ma = true;
                            }
                            if (phaseMovement == conflict.MovementB)
                            {
                                mb = true;
                            }
                        }
                        if (ma == true && mb == true)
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
            }
           
            return isValid;
        }
    }
}
