string[] lines = File.ReadAllLines("input.txt");

Dictionary<int, List<int>> graph = new();

foreach (string line in lines)
{
    string[] splited = line.Split("-");
    string left = splited[0], rightWhole = splited[1];
    string[] eachRight = rightWhole.Split(",");

    foreach (string right in eachRight)
    {
        int l = int.Parse(left);
        int r = int.Parse(right);

        graph.TryAdd(l, new List<int>());
        graph.TryAdd(r, new List<int>());

        graph[l].Add(r);
        graph[r].Add(l);
    } 
}
int min = int.MaxValue;
int curMin = -1; 

foreach (var (node, adj) in graph)
{
    HashSet<int> visited = new();
    Queue<int> q = new();
    q.Enqueue(node);

    int max = 0;
    while (q.Count > 0)
    {
        int size = q.Count;
        for (int i = 0; i < size; i++)
        {
            int cur = q.Dequeue();
            foreach (int neighb in graph[cur])
            {
                if (visited.Contains(neighb)) continue;

                visited.Add(neighb);
                q.Enqueue(neighb);
            }
        }
        max += 1;
    }

    if (max < min)
    {
        min = max; 
        curMin = node;
    }
}

Console.WriteLine($"{curMin}: {min}");