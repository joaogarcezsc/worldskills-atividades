using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TreinoNivel2_SegundaResolucao_.Models
{
    public record SignalProgram(IReadOnlyList<Movement> Movements, IReadOnlyList<Phase> Phases, IReadOnlyList<Conflict> Conflicts, int LostTimePerPhase, int MinCyle, int MaxCycle);
}
