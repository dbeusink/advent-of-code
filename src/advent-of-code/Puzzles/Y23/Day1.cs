using Beusink.AdventOfCode.Components;

namespace Beusink.AdventOfCode.Puzzles.Y23;

internal sealed class Day1 : IPuzzle
{
    public PuzzleIdentifier Identifier
        => new(2023, 1, "Trebuchet?!");

    public Task<string> SolvePartOne(string[] input, CancellationToken cancellationToken)
    {
        var sum = input.Select(x => GetDigits(x)).Sum();
        return Task.FromResult(sum.ToString());

        static int GetDigits(ReadOnlySpan<char> calibration)
        {
            var indexLeft = calibration.IndexOfAnyInRange('0', '9');
            var indexRight = calibration.LastIndexOfAnyInRange('0', '9');
            return int.Parse([calibration[indexLeft], calibration[indexRight]]);
        }
    }

    public Task<string> SolvePartTwo(string[] input, CancellationToken cancellationToken)
    {
        var sum = input.Select(x => GetDigits(x)).Sum();
        return Task.FromResult(sum.ToString());

        static int GetDigits(ReadOnlySpan<char> calibration)
        {
            ReadOnlySpan<string> spelledDigits = ["one", "two", "three", "four", "five", "six", "seven", "eight", "nine"];

            var spelledLeft = GetSpelledIndexLeft(calibration, spelledDigits);
            var indexLeft = calibration.IndexOfAnyInRange('0', '9');
            var digitLeft = indexLeft >= 0 && (indexLeft < spelledLeft.Index || spelledLeft.Index < 0)
                ? int.Parse([calibration[indexLeft]])
                : spelledLeft.Digit;

            var spelledRight = GetSpelledIndexRight(calibration, spelledDigits);
            var indexRight = calibration.LastIndexOfAnyInRange('0', '9');
            var digitRight = indexRight > spelledRight.Index
                ? int.Parse([calibration[indexRight]])
                : spelledRight.Digit;

            return (digitLeft * 10) + digitRight;

            static (int Index, int Digit) GetSpelledIndexLeft(ReadOnlySpan<char> calibration, ReadOnlySpan<string> spelledDigits)
            {
                var leastCalibrationIndex = -1;
                var leastIndex = -1;
                for(var i=0; i<spelledDigits.Length; i++)
                {
                    var calibrationIndex = calibration.IndexOf(spelledDigits[i]);
                    if (calibrationIndex >= 0 && (calibrationIndex < leastCalibrationIndex || leastCalibrationIndex < 0))
                    {
                        leastCalibrationIndex = calibrationIndex;
                        leastIndex = i;
                    }
                }

                return (leastCalibrationIndex, leastIndex + 1);
            }

            static (int Index, int Digit) GetSpelledIndexRight(ReadOnlySpan<char> calibration, ReadOnlySpan<string> spelledDigits)
            {
                var leastCalibrationIndex = -1;
                var leastIndex = -1;
                for(var i=0; i<spelledDigits.Length; i++)
                {
                    var calibrationIndex = calibration.LastIndexOf(spelledDigits[i]);
                    if (calibrationIndex >= 0 && (calibrationIndex > leastCalibrationIndex || leastCalibrationIndex < 0))
                    {
                        leastCalibrationIndex = calibrationIndex;
                        leastIndex = i;
                    }
                }

                return (leastCalibrationIndex, leastIndex + 1);
            }
        }
    }
}
