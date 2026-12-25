using AverageCalculator.Models;
using AverageCalculator.Services;

DetectorFrame frame1 = new DetectorFrame(new Dictionary<string, int>() { { "m1", 40 }, {"m2", 30 } });
DetectorFrame frame2 = new DetectorFrame(new Dictionary<string, int>() { { "m1", 60 }});
DetectorFrame frame3 = new DetectorFrame(new Dictionary<string, int>() { { "m1", 10 }, { "m2", 20 } });

List<DetectorFrame> frames = new List<DetectorFrame>() { frame1, frame2, frame3 };

var avarageFrames = AvarageFrames.Calculate(frames);

foreach (var frame in avarageFrames)
{
    Console.WriteLine($"Movement: {frame.Key}, Avarage: {frame.Value}");
}