using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TreinoNivel2_SegundaResolucao_.Models;

namespace TreinoNivel2_SegundaResolucao_.Services.Validation
{
    public static class InvalidGreenBoundsValidation
    {
        public static bool Validator(SignalProgram program)
        {
            bool isValid = true;

            foreach (var phase in program.Phases)
            {
                if(phase.MinGreen <= 0 || phase.MaxGreen <= 0 || phase.MinGreen > phase.MaxGreen)
                {
                    isValid = false;
                    break;
                }
                
            }

            return isValid;
        }
    }
}
