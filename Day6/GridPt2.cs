
string[] lines = File.ReadAllLines("input.txt");

Dictionary<int, List<int>> graph = new();

foreach (string line in lines)
{
    string[] splited = line.Split("-");
    int l = int.Parse(splited[0]);

    foreach (string right in splited[1].Split(","))
    {
        int r = int.Parse(right);

        graph.TryAdd(l, new List<int>());
        graph.TryAdd(r, new List<int>());

        graph[l].Add(r);
        graph[r].Add(l);
    }
}

Dictionary<int, int> BFS(int start)
{
    Dictionary<int, int> distances = new();
    Queue<int> q = new();

    distances[start] = 0;
    q.Enqueue(start);

    while (q.Count > 0)
    {
        int cur = q.Dequeue();

        foreach (int neighb in graph[cur])
        {
            if (distances.ContainsKey(neighb))
                continue;

            distances[neighb] = distances[cur] + 1;
            q.Enqueue(neighb);
        }
    }

    return distances;
}

int[] corners = graph
    .Where(kv => kv.Value.Count == 2)
    .Select(kv => kv.Key)
    .ToArray();

if (corners.Length != 4)
    throw new Exception($"Expected 4 corners, found {corners.Length}");

int cornerA = -1;
int cornerB = -1;
int shortest = int.MaxValue;

foreach (int a in corners)
{
    var distances = BFS(a);

    foreach (int b in corners)
    {
        if (a == b) continue;

        if (distances[b] < shortest)
        {
            shortest = distances[b];
            cornerA = a;
            cornerB = b;
        }
    }
}

int sideLength = shortest;
var distA = BFS(cornerA);
var distB = BFS(cornerB);

Dictionary<int, (int u, int v)> localCoords = new();

foreach (int node in graph.Keys)
{
    int da = distA[node];
    int db = distB[node];

    int u = (da - db + sideLength) / 2;
    int v = (da + db - sideLength) / 2;

    localCoords[node] = (u, v);
}

(int x, int y) Transform(
    (int u, int v) p,
    bool swap,
    int sx,
    int sy,
    int tx,
    int ty)
{
    if (!swap)
        return (tx + sx * p.u, ty + sy * p.v);

    return (tx + sx * p.v, ty + sy * p.u);
}

List<(bool swap, int sx, int sy, int tx, int ty)> solutions = new();

var p1 = localCoords[1];

foreach (bool swap in new[] { false, true })
{
    foreach (int sx in new[] { -1, 1 })
    {
        foreach (int sy in new[] { -1, 1 })
        {
            int tx = swap
                ? 47 - sx * p1.v
                : 47 - sx * p1.u;

            int ty = swap
                ? 30 - sy * p1.u
                : 30 - sy * p1.v;

            var p2 = Transform(localCoords[2], swap, sx, sy, tx, ty);
            var p3 = Transform(localCoords[3], swap, sx, sy, tx, ty);

            if (p2 == (29, 59) && p3 == (56, 35))
            {
                solutions.Add((swap, sx, sy, tx, ty));
            }
        }
    }
}

if (solutions.Count != 1)
    throw new Exception($"Expected 1 orientation, found {solutions.Count}");

var solution = solutions.Single();

var result = Transform(
    localCoords[2026],
    solution.swap,
    solution.sx,
    solution.sy,
    solution.tx,
    solution.ty
);

Console.WriteLine($"Part 2: {result.x}, {result.y}");
