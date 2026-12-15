using AdventOfCode;

Console.WriteLine("\u001b[1;92m-- Advent of Code --\u001b[0m");

var commands = GetCommands();
GlobalSettings.LoadFromCommands(commands);

try
{
    var solver = new PuzzleSolver();
    if (commands.TryGetValue('d', out string? dayText)
        && commands.TryGetValue('y', out string? yearText)
        && int.TryParse(dayText, out int day)
        && int.TryParse(yearText, out int year))
    {
        solver.SolvePuzzle(year, day);
    }
    else
    {
        solver.SolveAllPuzzles();
    }
}
catch(Exception ex)
{
    Console.WriteLine($"\u001b[1;91mUnhandled exception not caught by {nameof(PuzzleSolver)}: {ex.Message}\u001b[0m");
    throw; // Debug
}

Dictionary<char, string> GetCommands()
{
    var commands = new Dictionary<char, string>();
    for(int i=0; i<args.Length; i++)
    {
        switch(args[i])
        {
            case "-d":
            {
                commands.Add('d', args[i++ + 1]);
                break;
            }
            case "-v":
            {
                commands.Add('v', string.Empty);
                break;
            }
        }
    }

    return commands;
}