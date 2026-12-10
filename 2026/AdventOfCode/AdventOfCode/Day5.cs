using System.Text.RegularExpressions;

namespace AdventOfCode;

public class Day5 : IDay
{
    private string Filename { get; set; }

    public Day5(string filename)
    {
        Filename = filename;
    }

    private List<Func<long, long>> ParseButtons()
    {
        var buttons = File.ReadLines(Filename).First().Trim()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(b => b.Substring(1, b.Length - 2));

        var functions = new List<Func<long, long>>();

        foreach (var button in buttons)
        {
            if (button.StartsWith("*"))
            {
                long a = long.Parse(button[1..]);
                functions.Add(v => v * a);
            }
            else if (button.StartsWith("/"))
            {
                long a = long.Parse(button[1..]);
                functions.Add(v => v / a);
            }
            else if (button.Contains("->"))
            {
                var parts = button.Split("->");
                string src = parts[0], dest = parts[1];
                functions.Add(v => long.Parse(v.ToString().Replace(src, dest)));
            }
            else if (button == "oct")
            {
                functions.Add(v => long.Parse(Convert.ToString(v, 8)));
            }
            else if (button == "bksp")
            {
                functions.Add(v => v / 10); // 26 -> 2 -> 0 -> 0
            }
            else if (Regex.IsMatch(button, @"^\d+$"))
            {
                string digits = button;
                functions.Add(v => v == 0 ? long.Parse(digits) : long.Parse(v + digits));
            }
        }
        return functions;
    }

    public void Run(bool part2)
    {
        var buttons = ParseButtons();
        int maxDepth = part2 ? int.MaxValue : 3;
        const long limit = 9999;

        var visited = new HashSet<long> { 0 };
        var queue = new Queue<(long value, int depth)>();
        queue.Enqueue((0, 0));

        while (queue.Count > 0)
        {
            var (value, depth) = queue.Dequeue();
            if (depth == maxDepth) continue;

            foreach (var press in buttons)
            {
                long next = press(value);
                if (part2 && next > limit)
                    continue;

                if (visited.Add(next))
                    queue.Enqueue((next, depth + 1));
            }
        }

        Console.WriteLine(visited.Sum());
    }
}