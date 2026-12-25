using RateDistributor.Models;
using RateDistributor.Services;

//Teste 01
Participant participant1 = new Participant("João", 2);
Participant participant2 = new Participant("Maria", 3);
Participant participant3 = new Participant("Pedro", 5);
List<Participant> participants = new List<Participant>() { participant1, participant2, participant3 };
int tot = 100;
Distributor.Calculate(participants, tot);
Console.WriteLine("---------------------------");

//Teste 02
participant1 = new Participant("João", 2);
participant2 = new Participant("Maria", 2);
participant3 = new Participant("Pedro", 2);
participants = new List<Participant>() { participant1, participant2, participant3 };
tot = 10;
Distributor.Calculate(participants, tot);
Console.WriteLine("---------------------------");

//Teste 03
participant1 = new Participant("João", 2);
participant2 = new Participant("Maria", 2);
participant3 = new Participant("Pedro", 2);
Participant participant4 = new Participant("Lucas", 2);
participants = new List<Participant>() { participant1, participant2, participant3, participant4};
tot = 2;
Distributor.Calculate(participants, tot);
Console.WriteLine("---------------------------");

//Teste 04
participant1 = new Participant("João", 2);
participant2 = new Participant("Maria", 2);
participant3 = new Participant("Pedro", 2);
participants = new List<Participant>() { participant1, participant2, participant3};
tot = 0;
Distributor.Calculate(participants, tot);
Console.WriteLine("---------------------------");

//Teste 05
participant1 = new Participant("João", 2);
participant2 = new Participant("Maria", 2);
participant3 = new Participant("Pedro", 2);
participants = new List<Participant>() { };
tot = 100;
Distributor.Calculate(participants, tot);
Console.WriteLine("---------------------------");

//Teste 06
participant1 = new Participant("João", 3);
participant2 = new Participant("Maria", 3);
participant3 = new Participant("Pedro", 2);
participants = new List<Participant>() { participant1, participant2, participant3 };
tot = 100;
Distributor.Calculate(participants, tot);
Console.WriteLine("---------------------------");