#pragma warning disable CS8321

#region Part1
static void Part1()
{
    var lines = File.ReadAllLines("input");

    var operators = lines.Last().Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();

    var operands = lines.Take(lines.Length - 1)
        .Select(line => line.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToList())
        .ToList();

    var transposedOperands = Enumerable.Range(0, operands[0].Count)
        .Select(col => operands.Select(row => row[col]))
        .ToList();

    var results = transposedOperands.Select((col, index) =>
    {
        var op = operators[index];
        return op switch
        {
            "+" => col.Sum(),
            "*" => col.Aggregate(1L, (a, b) => a * b),
            _ => throw new InvalidOperationException($"Unknown operator: {op}")
        };
    }).ToList();

    Console.WriteLine(results.Sum());
}
#endregion

#region Part2
static void Part2()
{
    var lines = File.ReadAllLines("input");

    var operators = lines.Last().Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();

    var columns = Enumerable.Range(0, lines.First().Length)
        .Select(col => string.Join("", lines.Take(lines.Length - 1).Select(line => line[col])))
        .ToList();

    var operands = TakeOperands(columns);

    var results = operands.Select((col, index) =>
    {
        var op = operators[index];
        return op switch
        {
            "+" => col.Sum(),
            "*" => col.Aggregate(1L, (a, b) => a * b),
            _ => throw new InvalidOperationException($"Unknown operator: {op}")
        };
    }).ToList();

    Console.WriteLine(results.Sum());
}

/** Linq can do this too, thanks copilot
 * return columns
 *       .Select((col, idx) => new { col, idx })
 *       .GroupBy(x => columns.Take(x.idx + 1).Count(c => string.IsNullOrWhiteSpace(c)))
 *       .Select(g => g.Where(x => !string.IsNullOrWhiteSpace(x.col))
 *           .Select(x => long.Parse(x.col))
 *           .ToList());
 **/

static IEnumerable<List<long>> TakeOperands(List<string> columns)
{
    using (var enumerator = columns.GetEnumerator())
    {
        do
        {
            var chunk = ChunkOperands(enumerator).ToList();
            foreach (var item in chunk)
            {
                enumerator.MoveNext();
            }
            yield return chunk;
        } while (enumerator.MoveNext());
        yield break;
    }
}

static IEnumerable<long> ChunkOperands(IEnumerator<string> enumerator)
{
    while (true)
    {
        var chunk = new List<long>();
        if (!enumerator.MoveNext())
        {
            yield break;
        }
        if (string.IsNullOrWhiteSpace(enumerator.Current))
        {
            yield break;
        }
        yield return long.Parse(enumerator.Current);
    }
}
#endregion