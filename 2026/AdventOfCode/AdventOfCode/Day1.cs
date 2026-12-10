namespace AdventOfCode;

public class Day1 : IDay
{
    private string Filename { get; set; }
    
    public Day1(string filename)
    {
        Filename = filename;
    }
    
    public void Run(bool part2)
    {
        StreamReader streamReader = new(File.OpenRead(Filename));
        Dictionary<int, int> frequencyMap = new();
        foreach (var line in streamReader.ReadToEnd().Split(("\n")).Where(s => !string.IsNullOrWhiteSpace(s)))
        {
            var value = int.Parse(line);
            if (frequencyMap.ContainsKey(value))
            {
                frequencyMap[value]++;
            } else {
                frequencyMap[value] = 1;
            }
        }

        if (part2)
        {
            var reverseSortedMap  = frequencyMap.OrderBy(x => x.Value).ToList();
            Console.Write("Second part: ");
            Console.WriteLine(reverseSortedMap[0].Key * reverseSortedMap[1].Key * reverseSortedMap[2].Key);
        }
        else
        {
            var sortedMap  = frequencyMap.OrderByDescending(x => x.Value).ToList();
            Console.Write("First part: ");
            Console.WriteLine(sortedMap[0].Key * sortedMap[1].Key * sortedMap[2].Key);
        }
    }

}