using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgramValidator.Models
{
    public record Municipality(string? ID, int Priority, int? MinimumNeed, string ReservoirId);
}
