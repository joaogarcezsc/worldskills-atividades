using ProgramValidator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgramValidator.Services.Validation
{
    public static class DuplicateIdentificate
    {
        public static bool Validate(List<Municipality> municipalities)
        {
            bool invalidId = false;
            List<string?> municipalitiesId = new List<string?>();
            foreach (var municipality in municipalities)
            {
                if (!municipalitiesId.Contains(municipality.ID))
                {
                    municipalitiesId.Add(municipality.ID);
                }
                else
                {
                    invalidId = true;
                    break;
                }
            }
            foreach (var id in municipalitiesId)
            {
               if(id == null)
                {
                    invalidId = true;
                    break;
                }
            }
            return invalidId;
        }
    }
}
