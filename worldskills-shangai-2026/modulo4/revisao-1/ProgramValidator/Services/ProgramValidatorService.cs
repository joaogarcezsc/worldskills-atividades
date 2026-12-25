using ProgramValidator.Models;
using ProgramValidator.Services.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgramValidator.Services
{
    public static class ProgramValidatorService
    {
        public static Validator Validate(WaterProgram? program)
        {
            bool isValid = true;
            List<string> issues = new List<string>();

            if(program == null)
            {
                isValid = false;
                if(!issues.Contains("erro de plano ausente"))
                {
                    issues.Add("erro de plano ausente");
                }
            }
            else
            {
                if(program.Municipalities == null || program.Reservoirs == null)
                {
                    isValid = false;
                    if (!issues.Contains("erro de coleção ausente"))
                    {
                        issues.Add("erro de coleção ausente");
                    }
                }
                else if(program.Municipalities.Count <= 0 || program.Reservoirs.Count <= 0)
                {
                    isValid = false;
                    if (!issues.Contains("erro de plano vazio"))
                    {
                        issues.Add("erro de plano vazio");
                    }
                }
                else
                {                   
                    if (DuplicateIdentificate.Validate(program.Municipalities))
                    {
                        isValid = false;
                        if (!issues.Contains("erro de identificador duplicado ou vazio"))
                        {
                            issues.Add("erro de identificador duplicado ou vazio");
                        }
                    }

                    if (InexistReference.Validate(program.Municipalities, program.Reservoirs))
                    {
                        isValid = false;
                        if (!issues.Contains("erro de referência"))
                        {
                            issues.Add("erro de referência");
                        }
                    }

                    bool invalidPriority = false;
                    foreach (var municipality in program.Municipalities)
                    {
                       if(municipality.Priority < 1 || municipality.Priority > 5)
                        {
                            invalidPriority = true;
                            break;
                        } 
                    }
                    if (invalidPriority)
                    {
                        isValid = false;
                        if (!issues.Contains("erro de prioridade"))
                        {
                            issues.Add("erro de prioridade");
                        }
                    }
                }
            }
                return new Validator(isValid, issues);
        }
    }
}
