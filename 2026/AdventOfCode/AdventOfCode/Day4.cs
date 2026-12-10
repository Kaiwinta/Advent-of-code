namespace AdventOfCode;

public class Day4 : IDay
{
    private string Filename { get; set; }

    public Day4(string filename)
    {
        Filename = filename;
    }

    private static bool PeriodWorks(string barcode, int p)
    {
        for (int r = 0; r < p; r++)
        {
            char required = '?';
            for (int j = r; j < barcode.Length; j += p)
            {
                char c = barcode[j];
                if (c == '?') continue;
                if (required == '?') required = c;
                else if (required != c) return false;
            }
        }
        return true;
    }

    private static int MinInstructions(string barcode)
    {
        for (int p = 1; p <= barcode.Length; p++)
        {
            if (PeriodWorks(barcode, p))
                return p;
        }
        return barcode.Length;
    }

    public void Run(bool part2)
    {
        var barcodes = File.ReadAllLines(Filename)
            .Select(l => l.Trim())
            .Where(l => l.Length > 0);

        if (part2)
        {
            var barcode = string.Concat(barcodes);
            Console.WriteLine($"Instructions: {MinInstructions(barcode)}");;
            return;
        }
        
        long total = 0;
        foreach (var code in barcodes)
        {
            total += MinInstructions(code);
        }
        Console.WriteLine($"Instructions: {total}");
    }
}