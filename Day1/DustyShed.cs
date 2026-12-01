int[] numbers = File.ReadAllLines("input.txt")
                .Select(int.Parse)
                .ToArray();

Dictionary<int, int> counter = new();
foreach (int number in numbers)
{
    counter[number] = counter.GetValueOrDefault(number, 0) + 1;
}

PriorityQueue<int, int> top3 = new();
foreach (var (value, count) in counter)
{
    top3.Enqueue(value, count);
    if (top3.Count > 3)
    {
        top3.Dequeue();
    }
} 

int result1 = top3.Dequeue();
int result2 = top3.Dequeue();
int result3 = top3.Dequeue();
int resultMultiply = result1 * result2 * result3;

Console.WriteLine($"{result1} * {result2} * {result3} = {resultMultiply}");