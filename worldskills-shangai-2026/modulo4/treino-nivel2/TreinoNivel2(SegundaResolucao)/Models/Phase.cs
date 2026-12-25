using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TreinoNivel2_SegundaResolucao_.Models
{
    public record Phase(string Id,  IReadOnlyList<string> MovementIds, bool IsPedestrian, int MinGreen, int MaxGreen, int? PedestrianWalk);
}
