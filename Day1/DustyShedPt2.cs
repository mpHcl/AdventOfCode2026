int[] numbers = File.ReadAllLines("input.txt")
                .Select(int.Parse)
                .ToArray();

Dictionary<int, int> counter = new();
foreach (int number in numbers)
{
    counter[number] = counter.GetValueOrDefault(number, 0) + 1;
}

PriorityQueue<int, int> bottom3 = new(    
    Comparer<int>.Create((a, b) => b.CompareTo(a))
);
foreach (var (value, count) in counter)
{
    bottom3.Enqueue(value, count);
    if (bottom3.Count > 3)
    {
        bottom3.Dequeue();
    }
 }

int result1 = bottom3.Dequeue();
int result2 = bottom3.Dequeue();
int result3 = bottom3.Dequeue();
int resultMultiply = result1 * result2 * result3;

Console.WriteLine($"{result1} * {result2} * {result3} = {resultMultiply}");