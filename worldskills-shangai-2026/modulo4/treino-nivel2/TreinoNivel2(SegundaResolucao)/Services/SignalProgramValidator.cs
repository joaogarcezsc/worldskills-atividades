using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TreinoNivel2_SegundaResolucao_.Models;
using TreinoNivel2_SegundaResolucao_.Services.Validation;

namespace TreinoNivel2_SegundaResolucao_.Services
{
    public static class SignalProgramValidator
    {
        public static ValidateResult Validate(SignalProgram? Program)
        {
            bool isValide = true;
            List<String> Issues = new List<string>() { };

            //Program Verificaton
            if (Program  == null ||Program.Phases == null || Program.Phases.Count <= 0)
            {
                isValide = false;
                if (!Issues.Contains("empty-program"))
                {
                    Issues.Add("empty-program");
                }
            }
            else
            {
                if (!UnknowMovementValidation.Validator(Program))
                {
                    isValide = false;
                    if (!Issues.Contains("unknown-movement")){
                        Issues.Add("unknown-movement");
                    }
                }
                if (!ConflictingMovementsValidation.Validator(Program))
                {
                    isValide = false;
                    if (!Issues.Contains("conflicting-movements")){
                        Issues.Add("conflicting-movements");
                    }
                }
                if (!InvalidGreenBoundsValidation.Validator(Program))
                {
                    isValide = false;
                    if (!Issues.Contains("invalid-green-bounds"))
                    {
                        Issues.Add("invalid-green-bounds");
                    }
                }
                if (!InvalidCycleBoundsValidation.Validator(Program))
                {
                    isValide = false;
                    if (!Issues.Contains("invalid-cycle-bounds"))
                    {
                        Issues.Add("invalid-cycle-bounds");
                    }
                }
                if (!InvalidCycleBoundsValidation.Validator(Program))
                {
                    isValide = false;
                    if (!Issues.Contains("missing-pedestrian-walk"))
                    {
                        Issues.Add("missing-pedestrian-walk");
                    }
                }
            }

            ValidateResult result = new ValidateResult(isValide, Issues);
            return result;

        }
    }
}
