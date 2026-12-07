
using System.Text.RegularExpressions;

string[] lines = File.ReadAllLines("input.txt");

HashSet<string> locations = new();

List<Equation> equations = new();
List<Equation> yEquations = new();

void AddEquation(Dictionary<string, double> coefficients, double value)
{
    equations.Add(new Equation(coefficients, value));
}

// Parsowanie instrukcji.
Regex fixedPattern = new(@"^(\w+) is at (\d+),(\d+)$");
Regex relativePattern = new(
    @"^(\w+) is ([+-]\d+),([+-]\d+) from (\w+)$");
Regex betweenPattern = new(
    @"^(\w+) is between (\w+) and (\w+)$");

foreach (string line in lines)
{
    Match fixedMatch = fixedPattern.Match(line);
    Match relativeMatch = relativePattern.Match(line);
    Match betweenMatch = betweenPattern.Match(line);

    if (fixedMatch.Success)
    {
        string name = fixedMatch.Groups[1].Value;
        double fixedX = double.Parse(fixedMatch.Groups[2].Value);
        double fixedY = double.Parse(fixedMatch.Groups[3].Value);

        locations.Add(name);

        // X = fixedX
        AddEquation(
            new Dictionary<string, double> { [name] = 1 },
            fixedX
        );

        // Y = fixedY
        yEquations.Add(new Equation(
            new Dictionary<string, double> { [name] = 1 },
            fixedY
        ));
    }
    else if (relativeMatch.Success)
    {
        string name = relativeMatch.Groups[1].Value;
        double dx = double.Parse(relativeMatch.Groups[2].Value);
        double dy = double.Parse(relativeMatch.Groups[3].Value);
        string reference = relativeMatch.Groups[4].Value;

        locations.Add(name);
        locations.Add(reference);

        // name - reference = dx
        AddEquation(
            new Dictionary<string, double>
            {
                [name] = 1,
                [reference] = -1
            },
            dx
        );

        // name - reference = dy
        yEquations.Add(new Equation(
            new Dictionary<string, double>
            {
                [name] = 1,
                [reference] = -1
            },
            dy
        ));
    }
    else if (betweenMatch.Success)
    {
        string name = betweenMatch.Groups[1].Value;
        string first = betweenMatch.Groups[2].Value;
        string second = betweenMatch.Groups[3].Value;

        locations.Add(name);
        locations.Add(first);
        locations.Add(second);

        // 2 * name - first - second = 0
        AddEquation(
            new Dictionary<string, double>
            {
                [name] = 2,
                [first] = -1,
                [second] = -1
            },
            0
        );

        yEquations.Add(new Equation(
            new Dictionary<string, double>
            {
                [name] = 2,
                [first] = -1,
                [second] = -1
            },
            0
        ));
    }
    else
    {
        throw new Exception($"Unknown instruction: {line}");
    }
}

// Przygotowanie indeksów zmiennych.
List<string> names = locations.Order().ToList();

int n = names.Count;

Dictionary<string, int> indexes = names
    .Select((name, index) => (name, index))
    .ToDictionary(x => x.name, x => x.index);

// Rozwiązywanie układu równań metodą Gaussa-Jordana.
double Solve(List<Equation> system, string coordinate, string target)
{
    int rows = system.Count;
    int cols = n;

    double[,] matrix = new double[rows, cols + 1];

    for (int r = 0; r < rows; r++)
    {
        foreach (var (name, coefficient) in system[r].Coefficients)
            matrix[r, indexes[name]] += coefficient;

        matrix[r, cols] = system[r].Value;
    }

    int pivotRow = 0;
    int[] pivotForColumn = Enumerable.Repeat(-1, cols).ToArray();

    const double EPS = 1e-9;

    for (int col = 0; col < cols && pivotRow < rows; col++)
    {
        // Wybieramy najlepszy pivot.
        int bestRow = pivotRow;

        for (int r = pivotRow + 1; r < rows; r++)
        {
            if (Math.Abs(matrix[r, col]) >
                Math.Abs(matrix[bestRow, col]))
            {
                bestRow = r;
            }
        }

        if (Math.Abs(matrix[bestRow, col]) < EPS)
            continue;

        // Zamiana wierszy.
        for (int c = 0; c <= cols; c++)
        {
            (matrix[pivotRow, c], matrix[bestRow, c]) =
                (matrix[bestRow, c], matrix[pivotRow, c]);
        }

        // Normalizacja pivota.
        double pivot = matrix[pivotRow, col];

        for (int c = 0; c <= cols; c++)
            matrix[pivotRow, c] /= pivot;

        // Zerowanie pozostałych wierszy.
        for (int r = 0; r < rows; r++)
        {
            if (r == pivotRow)
                continue;

            double factor = matrix[r, col];

            for (int c = 0; c <= cols; c++)
                matrix[r, c] -= factor * matrix[pivotRow, c];
        }

        pivotForColumn[col] = pivotRow;
        pivotRow++;
    }

    // Sprawdzenie sprzeczności.
    for (int r = 0; r < rows; r++)
    {
        bool allZero = true;

        for (int c = 0; c < cols; c++)
        {
            if (Math.Abs(matrix[r, c]) > EPS)
            {
                allZero = false;
                break;
            }
        }

        if (allZero && Math.Abs(matrix[r, cols]) > EPS)
            throw new Exception($"Contradictory {coordinate} equations.");
    }

    // Sprawdzamy wyłącznie interesującą nas lokalizację.
    int targetColumn = indexes[target];

    if (pivotForColumn[targetColumn] == -1)
    {
        throw new Exception(
            $"Cannot uniquely determine {target} ({coordinate})."
        );
    }

    return matrix[pivotForColumn[targetColumn], cols];
}

// Rozwiązujemy osobno współrzędne X i Y lokalizacji X.
double resultX = Solve(equations, "X", "X");
double resultY = Solve(yEquations, "Y", "X");

Console.WriteLine($"X: {resultX:0.########}, {resultY:0.########}");

record Equation(Dictionary<string, double> Coefficients, double Value);
