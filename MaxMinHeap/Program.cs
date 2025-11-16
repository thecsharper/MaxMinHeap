int[] stream = { 2, 1, 5, 7, 2, 0, 5 };
var solver = new RunningMedian();

Console.WriteLine("Running medians:");
foreach (int n in stream)
{
    solver.Add(n);
    double m = solver.Median;
    Console.WriteLine(m % 1 == 0 ? m.ToString("F0") : m.ToString("F1"));
}

public class RunningMedian
{
    private readonly PriorityQueue<int, int> _maxHeap; // left half (max on top)
    private readonly PriorityQueue<int, int> _minHeap; // right half (min on top)

    public RunningMedian()
    {
        _maxHeap = new PriorityQueue<int, int>(Comparer<int>.Create((a, b) => b.CompareTo(a)));
        _minHeap = new PriorityQueue<int, int>();
    }

    public void Add(int num)
    {
        // Always add to max-heap (left half)
        _maxHeap.Enqueue(num, num);

        // Move the largest from left to right
        if (_maxHeap.Count > 0)
        {
            int top = _maxHeap.Dequeue();
            _minHeap.Enqueue(top, top);
        }

        // Balance: maxHeap can have at most one more element
        if (_maxHeap.Count < _minHeap.Count)
        {
            int top = _minHeap.Dequeue();
            _maxHeap.Enqueue(top, top);
        }
    }

    public double Median
    {
        get
        {
            if (_maxHeap.Count == 0) throw new InvalidOperationException("No numbers yet.");

            if (_maxHeap.Count > _minHeap.Count)
                return _maxHeap.Peek();
            else
                return (_maxHeap.Peek() + _minHeap.Peek()) / 2.0;
        }
    }
}