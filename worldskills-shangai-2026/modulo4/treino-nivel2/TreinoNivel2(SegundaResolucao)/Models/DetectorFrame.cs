using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TreinoNivel2_SegundaResolucao_.Models
{
    public record DetectorFrame(int TimeSecond, IReadOnlyDictionary<string, int> ArrivalsByMovement);
}
