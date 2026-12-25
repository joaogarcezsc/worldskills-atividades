using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenWave.Control.Services.Validation
{
    public static class InvalideCycleBoundsValidation
    {
        public static bool Validate(SignalProgram program)
        {
            bool isValid = true;

            if(program.MinCycle <= 0 || program.MaxCycle <= 0 || program.MinCycle > program.MaxCycle)
            {
                isValid = false;
            }

            return isValid;
        }
    }
}
