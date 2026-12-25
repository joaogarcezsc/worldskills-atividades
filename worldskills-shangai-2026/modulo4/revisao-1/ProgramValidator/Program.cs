using ProgramValidator.Models;
using ProgramValidator.Services;

//TESTE 01
WaterProgram program = null;
Validator validator = ProgramValidatorService.Validate(program);
Console.WriteLine(validator.IsValid);
foreach (var issue in validator.Issues)
{
    Console.WriteLine(issue);
}


//TESTE 02
Reservoir reservoir1 = new Reservoir("r1", 3);
Reservoir reservoir2 = new Reservoir("r2", 4);
List<Reservoir> reservoirs = new List<Reservoir>() { reservoir1, reservoir2 };

program = new WaterProgram(new List<Municipality>(), reservoirs);

validator = ProgramValidatorService.Validate(program);

Console.WriteLine(validator.IsValid);
foreach (var issue in validator.Issues)
{
    Console.WriteLine(issue);
}

//TESTE 03
Municipality municipality1 = new Municipality("m2", 2, 1, "r1");
Municipality municipality2 = new Municipality("m2", 3, 2, "r2");
Municipality municipality3 = new Municipality("m3", 4, 1, "r2");
Municipality municipality4 = new Municipality("m4", 2, 2, "r1");
List<Municipality> municipalities = new List<Municipality>() { municipality1, municipality2, municipality3, municipality4 };

program = new WaterProgram(municipalities, reservoirs);

validator = ProgramValidatorService.Validate(program);

Console.WriteLine(validator.IsValid);
foreach (var issue in validator.Issues)
{
    Console.WriteLine(issue);
}

//TESTE 04
municipality1 = new Municipality("m2", 2, 1, "r1");
municipality2 = new Municipality("m2", 3, 2, "r2");
municipality3 = new Municipality("m3", 4, 1, "r2");
municipality4 = new Municipality("m4", 7, 2, "r1");
municipalities = new List<Municipality>() { municipality1, municipality2, municipality3, municipality4 };

program = new WaterProgram(municipalities, reservoirs);

validator = ProgramValidatorService.Validate(program);

Console.WriteLine(validator.IsValid);
foreach (var issue in validator.Issues)
{
    Console.WriteLine(issue);
}