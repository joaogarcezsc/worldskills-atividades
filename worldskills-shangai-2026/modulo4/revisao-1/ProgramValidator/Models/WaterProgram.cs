using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgramValidator.Models
{
    public record WaterProgram(List<Municipality>? Municipalities, List<Reservoir>? Reservoirs);
}
