using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenWave.Control.Services.Validation
{
    public static class InvalidGreenBoundsValidation
    {
        public static bool Validate(SignalProgram program)
        {
            bool isValid = true;

            foreach (var phase in program.Phases)
            {
               if(phase.MinGreen <= 0 || phase.MaxGreen <= 0 || phase.MinGreen > phase.MaxGreen)
                {
                    isValid = false;
                }
            }

            return isValid;
        }
    }
}
