using ProgramValidator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgramValidator.Services.Validation
{
    public static class InexistReference
    {
        public static bool Validate(List<Municipality> municipalities, List<Reservoir> reservoirs)
        {
            bool inexistReference = false;

            List<string> idReservois = new List<string>();
            foreach (var reservoi in reservoirs)
            {
                idReservois.Add(reservoi.ID);
            }

            foreach (var municipality in municipalities)
            {
                if (string.IsNullOrWhiteSpace(municipality.ReservoirId))
                {
                    if (!idReservois.Contains(municipality.ReservoirId))
                    {
                        inexistReference = true;
                        break;
                    }
                }
            }
            return inexistReference;
        }
    }
}
