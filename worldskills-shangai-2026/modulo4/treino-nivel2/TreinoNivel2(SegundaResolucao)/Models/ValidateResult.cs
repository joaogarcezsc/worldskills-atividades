using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TreinoNivel2_SegundaResolucao_.Models
{
    public record ValidateResult(bool IsValid, IReadOnlyList<string> Issues);
}
