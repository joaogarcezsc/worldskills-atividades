using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TreinoNivel2_SegundaResolucao_.Models;

namespace TreinoNivel2_SegundaResolucao_.Services.Validation
{
    public static class InvalidCycleBoundsValidation
    {
        public static bool Validator(SignalProgram program)
        {
            bool isValid = true;

            if(program.MinCyle <= 0 || program.MaxCycle <= 0 || program.MinCyle > program.MaxCycle)
            {
                isValid = false;
            }

            return isValid;
        }
    }
}
