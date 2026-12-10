using System.Runtime.InteropServices;

namespace AdventOfCode;

public class Day2 : IDay
{
    private string Filename { get; set; }
    private string Order { get; set; } = "roygbv";
    private char Current {get; set;} = 'r';
    
    public Day2(string filename)
    {
        Filename = filename;
    }
    
    public void Run(bool part2)
    {
        Current = 'r';
        var distance = 0;
        StreamReader streamReader = new(File.OpenRead(Filename));
        var line =  streamReader.ReadLine();
        if (line is null)
            return;

        if (part2)
        {
            Console.WriteLine("Line is " + line);
            
            line = string.Concat(line.OrderByDescending(x => x == 'r' ? 10 : Order.IndexOf(x)));
            Console.WriteLine("Line is " + line);
            
        }
        
        foreach (var c  in line)
        {
            var currentIndex = Order.IndexOf(Current) + 1;
            var desiredIndex = Order.IndexOf(c) + 1;
            var currentDistance = (desiredIndex - currentIndex + 6) % 6;
            if (currentDistance == 0)
                currentDistance = 6;
            distance += currentDistance;
            Current = c;
        }
        
        Console.WriteLine(distance);
    }
}