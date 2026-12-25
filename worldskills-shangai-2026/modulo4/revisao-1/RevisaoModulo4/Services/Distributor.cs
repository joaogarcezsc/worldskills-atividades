using RateDistributor.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RateDistributor.Services
{
    public static class Distributor
    {
        public static Dictionary<string, int> Calculate(List<Participant>? participants, int? total)
        {
            Dictionary<string, int> distribution = new Dictionary<string, int>();

            if(participants != null && participants.Count() > 0 && total != null && total > 0)
            {
                bool wheightsValids = true;
                foreach (var participant in participants)
                {
                    if(participant.Wheigth <= 0)
                    {
                        wheightsValids = false;
                    }
                }

                if (wheightsValids)
                {
                    int sumWheigth = 0;
                    foreach (var participant in participants)
                    {
                        sumWheigth += participant.Wheigth;
                    }

                    double constant = (double)total / sumWheigth;

                    Dictionary<string, double> tempParcel = new Dictionary<string, double>();
                    foreach (var participant in participants)
                    {
                        tempParcel.Add(participant.Name, participant.Wheigth * constant);
                    }

                    Dictionary<string, int> intParcel = new Dictionary<string, int>();
                    Dictionary<string, double> restParcel = new Dictionary<string, double>();

                    foreach (var parcel in tempParcel)
                    {
                        intParcel.Add(parcel.Key, (int)Math.Floor(parcel.Value));
                        restParcel.Add(parcel.Key, parcel.Value - (int)Math.Floor(parcel.Value));
                    }

                    int sumParcel = 0;
                    foreach (var parcel in intParcel)
                    {
                        sumParcel += parcel.Value;
                    }

                    int? diference = total - sumParcel;
                    int cont = 0;

                    foreach (var restOrdenate in restParcel.OrderByDescending(x => x.Value).ToList())
                    {
                        if(cont < diference)
                        {
                            intParcel[restOrdenate.Key] += 1;
                            cont++;
                        }
                    }
                    distribution = intParcel;
                }
            }

            foreach (var item in distribution)
            {
                Console.WriteLine($"{item.Key}: {item.Value}");
            }

            return distribution;
        }
    }
}
