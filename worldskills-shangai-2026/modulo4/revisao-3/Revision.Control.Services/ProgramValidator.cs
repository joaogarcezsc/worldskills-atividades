using GreenWave.Control.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Revision.Control.Services
{
    public static class ProgramValidator
    {
        public static ValidationResult Validation(SignalProgram program)
        {
            bool isValid = true;
            List<string> issues = new List<string>();

            if(program == null || program.Phases.Count <= 0)
            {
                isValid = false;
                if (!issues.Contains("programa-iválido"))
                {
                    issues.Add("programa-inválido");
                }
            }
            else
            {
                bool movementsValid = true;
                foreach (var phase in program.Phases)
                {
                    foreach (var phaseMovement in phase.MovementIds)
                    {
                        if(!program.Movements.Any(m => m.ID == phaseMovement))
                        {
                            movementsValid = false;
                        }
                    }
                }
                if (!movementsValid)
                {
                    isValid = false;
                    if (!issues.Contains("fase-movimento-inválido"))
                    {
                        issues.Add("fase-movimento-inválido");
                    }
                }

                bool conflictValid = true;
                foreach (var phase in program.Phases)
                {
                    foreach (var conflict in program.Conflicts)
                    {
                        bool conflictA = false;
                        bool conflictB = false;
                        foreach (var phaseMovement in phase.MovementIds)
                        {
                            if (conflict.MovementA == phaseMovement)
                            {
                                conflictA = true;
                            }
                            if (conflict.MovementB == phaseMovement)
                            {
                                conflictB = true;
                            }
                        }
                        if (conflictA && conflictB)
                        {
                            conflictValid = false;
                            break;
                        }
                    }
                    if (!conflictValid)
                    {
                        break;
                    }
                }
                if (!conflictValid)
                {
                    isValid = false;
                    if (!issues.Contains("fase-com-conflito"))
                    {
                        issues.Add("fase-com-conflito");
                    }
                }


                foreach (var phase in program.Phases)
                {
                    if(phase.MinGreen <= 0 || phase.MaxGreen <= 0 || phase.MaxGreen < phase.MinGreen)
                    {
                        isValid = false;
                        if (!issues.Contains("limite-verde-inválido"))
                        {
                            issues.Add("limite-verde-inválido");
                        }
                        break;
                    }
                }

                if(program.MinCycle <= 0 || program.MaxCycle <= 0 || program.MaxCycle < program.MinCycle)
                {
                    isValid = false;
                    if (!issues.Contains("limite-ciclo-inválido"))
                    {
                        issues.Add("limite-ciclo-inválido");
                    }
                }

                foreach (var phase in program.Phases)
                {
                    if(phase.IsPedestrian && phase.PedestrianWalk <= 0)
                    {
                        isValid = false;
                        if (!issues.Contains("travessia-pedestre-inválido"))
                        {
                            issues.Add("travessia-pedestre-inválido");
                        }
                        break;
                    }
                }

            }
                return new ValidationResult(isValid, issues);
        }
    }
}
