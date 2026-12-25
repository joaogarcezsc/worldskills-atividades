using AverageCalculator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AverageCalculator.Services
{
    public static class AvarageFrames
    {
        public static Dictionary<string, double> Calculate(List<DetectorFrame> frames)
        {
            Dictionary<string, int> movementsFramesQnt = new Dictionary<string, int>();

            foreach (var frame in frames)
            {
                foreach (var eventFrame in frame.Events)
                {
                    if (movementsFramesQnt.ContainsKey(eventFrame.Key))
                    {
                        movementsFramesQnt[eventFrame.Key]++;
                    }
                    else
                    {
                        movementsFramesQnt.Add(eventFrame.Key, 0);
                    }
                }
            }

            Dictionary<string, int> movementsFramesSum = new Dictionary<string, int>();

            foreach (var frame in frames)
            {
                foreach (var eventFrame in frame.Events)
                {
                    if (movementsFramesSum.ContainsKey(eventFrame.Key))
                    {
                        movementsFramesSum[eventFrame.Key] += eventFrame.Value;
                    }
                    else
                    {
                        movementsFramesSum.Add(eventFrame.Key, eventFrame.Value);
                    }
                }
            }

            Dictionary<string, double> movementsFramesMed = new Dictionary<string, double>();

            foreach (var frameSum in movementsFramesSum)
            {
                foreach (var frameQnt in movementsFramesQnt)
                {
                    if(frameSum.Key == frameQnt.Key)
                    {
                        movementsFramesMed.Add(frameQnt.Key, Math.Round((double)frameSum.Value / frameQnt.Value, 4, MidpointRounding.AwayFromZero));
                    }
                }
            }

            return movementsFramesMed;

        }
    }
}
