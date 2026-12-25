using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgramValidator.Models
{
    public record Validator(bool IsValid, List<string> Issues);
}
