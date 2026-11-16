/*
============================================================
HOMEWORK 8 SOLUTION: Heaps and Priority Queues
============================================================

PART A: Trace by hand

A1. Insert 15, 40, 25, 50, 10, 45 into an empty max heap.
    Insert 15: [15]                          0 swaps
    Insert 40: [40, 15]                      1 swap  (40 > 15)
    Insert 25: [40, 15, 25]                  0 swaps (25 < 40)
    Insert 50: [50, 40, 25, 15]              2 swaps (50 > 15, then 50 > 40)
    Insert 10: [50, 40, 25, 15, 10]          0 swaps (10 < 40)
    Insert 45: [50, 40, 45, 15, 10, 25]      1 swap  (45 > 25, then 45 < 50, stop)

A2. RemoveMax two times on [50, 40, 45, 15, 10, 25].
    1st: returns 50. Move 25 to the top: [25, 40, 45, 15, 10].
         Larger child is 45, swap: [45, 40, 25, 15, 10]. 25 has no children, stop.
         Result: [45, 40, 25, 15, 10]
    2nd: returns 45. Move 10 to the top: [10, 40, 25, 15].
         Larger child is 40, swap: [40, 10, 25, 15].
         Child of 10 is 15, 15 > 10, swap: [40, 15, 25, 10]. Stop.
         Result: [40, 15, 25, 10]

A3. BuildMaxHeap on [5, 12, 3, 20, 8, 15, 1].
    n = 7, so the first Heapify starts at n / 2 - 1 = 2.
    This is the last vertex that has a child. Everything after it is a leaf,
    and a leaf is already a heap.
    Heapify(2): 3 vs child 15 (and 1). Swap.      [5, 12, 15, 20, 8, 3, 1]
    Heapify(1): 12 vs children 20 and 8. Swap 20. [5, 20, 15, 12, 8, 3, 1]
    Heapify(0): 5 vs children 20 and 15. Swap 20. [20, 5, 15, 12, 8, 3, 1]
                5 vs children 12 and 8. Swap 12.  [20, 12, 15, 5, 8, 3, 1]
    Final max heap: [20, 12, 15, 5, 8, 3, 1]

A4. First two rounds of heap sort on [20, 12, 15, 5, 8, 3, 1].
    Round 1: swap 20 and 1, heap size 6, Heapify(0).
             [15, 12, 3, 5, 8, 1 | 20]      sorted part: [20]
    Round 2: swap 15 and 1, heap size 5, Heapify(0).
             [12, 8, 3, 5, 1 | 15, 20]      sorted part: [15, 20]

A5. Insert 15, 40, 25, 50, 10, 45 into an empty min heap.
    Final array: [10, 15, 25, 50, 40, 45]

A6. Big O table
    Way to build it    Insert      Peek    RemoveMax
    Unsorted list      O(1)        O(n)    O(n)
    Sorted list        O(n)        O(1)    O(1)
    Binary heap        O(log n)    O(1)    O(log n)

    A binary heap is the usual choice because nothing is slow. An unsorted list
    is slow to find the max, and a sorted list is slow to insert. A heap keeps
    the max on top in O(1) and only walks one path (about log n levels) to
    insert or remove.

A7. Two real-life examples (any good examples are fine):
    1. Hospital ER: items are patients, priority is how serious they are.
    2. Printer queue: items are print jobs, priority is how urgent or short
       the job is.
    (Others: CPU scheduling, airline boarding groups, game events by time.)

B5. TopK Big O: O(n log k).
    We look at each of the n scores once, and each Enqueue/Dequeue costs
    O(log k) because the queue never holds more than k + 1 items.
    Sorting the whole array is O(n log n). When k is small (like top 10 of a
    million), log k is much smaller than log n, and we never sort the rest.
============================================================
*/

using System;
using System.Collections.Generic;

// ---------- B1: Min priority queue using a min heap ----------
class MinPriorityQueue
{
    private List<int> heap = new List<int>();

    // O(log n): add at the end, move up while SMALLER than the parent
    public void Insert(int priority)
    {
        heap.Add(priority);
        int current = heap.Count - 1;

        while (current > 0 && heap[current] < heap[Parent(current)])
        {
            Swap(current, Parent(current));
            current = Parent(current);
        }
    }

    // O(1): the smallest item is at index 0
    public int Peek()
    {
        if (IsEmpty) throw new InvalidOperationException("Empty queue");
        return heap[0];
    }

    // O(log n): save the top, move the last item up, sink it down
    public int RemoveMin()
    {
        if (IsEmpty) throw new InvalidOperationException("Empty queue");

        int min = heap[0];
        heap[0] = heap[heap.Count - 1];
        heap.RemoveAt(heap.Count - 1);

        if (heap.Count > 0)
            SinkDown(0);

        return min;
    }

    // Swap with the SMALLER child while a child is smaller
    private void SinkDown(int index)
    {
        while (true)
        {
            int minIndex = index;
            int left = 2 * index + 1;
            int right = 2 * index + 2;

            if (left < heap.Count && heap[left] < heap[minIndex])
                minIndex = left;
            if (right < heap.Count && heap[right] < heap[minIndex])
                minIndex = right;

            if (minIndex == index)
                return;

            Swap(index, minIndex);
            index = minIndex;
        }
    }

    private int Parent(int i)
    {
        return (i - 1) / 2;
    }

    private void Swap(int a, int b)
    {
        int temp = heap[a];
        heap[a] = heap[b];
        heap[b] = temp;
    }

    public int Count => heap.Count;
    public bool IsEmpty => heap.Count == 0;
}

class Program
{
    // ---------- B2: IsMaxHeap ----------
    // Check every parent against its children. O(n)
    static bool IsMaxHeap(int[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            int left = 2 * i + 1;
            int right = 2 * i + 2;

            if (left < arr.Length && arr[left] > arr[i])
                return false;
            if (right < arr.Length && arr[right] > arr[i])
                return false;
        }
        return true;   // an empty array or one item is a valid heap
    }

    // ---------- B3: Heap sort ----------
    // O(log n)
    static void Heapify(int[] arr, int size, int i)
    {
        int largest = i;
        int left = 2 * i + 1;
        int right = 2 * i + 2;

        if (left < size && arr[left] > arr[largest])
            largest = left;
        if (right < size && arr[right] > arr[largest])
            largest = right;

        if (largest != i)
        {
            int temp = arr[i];
            arr[i] = arr[largest];
            arr[largest] = temp;
            Heapify(arr, size, largest);
        }
    }

    // O(n)
    static void BuildMaxHeap(int[] arr)
    {
        int n = arr.Length;
        for (int i = n / 2 - 1; i >= 0; i--)
            Heapify(arr, n, i);
    }

    // O(n log n), small to large
    static void HeapSort(int[] arr)
    {
        BuildMaxHeap(arr);
        for (int end = arr.Length - 1; end > 0; end--)
        {
            int temp = arr[0];
            arr[0] = arr[end];
            arr[end] = temp;
            Heapify(arr, end, 0);
        }
    }

    // ---------- B4: TopK ----------
    // Keep a MIN priority queue with at most k items. O(n log k)
    static int[] TopK(int[] scores, int k)
    {
        if (k > scores.Length)
            k = scores.Length;

        PriorityQueue<int, int> pq = new PriorityQueue<int, int>();

        foreach (int s in scores)
        {
            pq.Enqueue(s, s);
            if (pq.Count > k)
                pq.Dequeue();          // remove the smallest
        }

        // The queue gives smallest first, so fill the result from the back.
        int[] result = new int[k];
        for (int i = k - 1; i >= 0; i--)
            result[i] = pq.Dequeue();

        return result;
    }

    static string Show(int[] arr)
    {
        return "[" + string.Join(", ", arr) + "]";
    }

    static void Main()
    {
        // B1
        Console.WriteLine("--- B1: MinPriorityQueue ---");
        MinPriorityQueue pq = new MinPriorityQueue();
        int[] values = { 15, 40, 25, 50, 10, 45 };
        foreach (int v in values)
            pq.Insert(v);

        Console.WriteLine("Peek(): " + pq.Peek());

        List<int> removed = new List<int>();
        while (!pq.IsEmpty)
            removed.Add(pq.RemoveMin());
        Console.WriteLine("RemoveMin order: " + string.Join(", ", removed));

        try
        {
            pq.RemoveMin();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine("RemoveMin() on empty queue: " + ex.Message);
        }
        Console.WriteLine();

        // B2
        Console.WriteLine("--- B2: IsMaxHeap ---");
        Console.WriteLine("[90, 70, 80, 30, 60, 50]: " + IsMaxHeap(new int[] { 90, 70, 80, 30, 60, 50 }));
        Console.WriteLine("[50, 40, 30, 45, 10]:     " + IsMaxHeap(new int[] { 50, 40, 30, 45, 10 }));
        Console.WriteLine("[10, 20, 30]:             " + IsMaxHeap(new int[] { 10, 20, 30 }));
        Console.WriteLine("[7]:                      " + IsMaxHeap(new int[] { 7 }));
        Console.WriteLine("[]:                       " + IsMaxHeap(new int[] { }));
        Console.WriteLine();

        // B3
        Console.WriteLine("--- B3: HeapSort ---");
        int[] heapArr = { 5, 12, 3, 20, 8, 15, 1 };
        BuildMaxHeap(heapArr);
        Console.WriteLine("After BuildMaxHeap: " + Show(heapArr) + "  IsMaxHeap: " + IsMaxHeap(heapArr));

        int[] sortArr = { 5, 12, 3, 20, 8, 15, 1 };
        HeapSort(sortArr);
        Console.WriteLine("After HeapSort:     " + Show(sortArr));
        Console.WriteLine();

        // B4
        Console.WriteLine("--- B4: TopK ---");
        int[] scores = { 42, 17, 99, 63, 8, 75, 31 };
        Console.WriteLine("TopK(" + Show(scores) + ", 3): " + string.Join(", ", TopK(scores, 3)));
    }
}

/*
Expected output:

--- B1: MinPriorityQueue ---
Peek(): 10
RemoveMin order: 10, 15, 25, 40, 45, 50
RemoveMin() on empty queue: Empty queue

--- B2: IsMaxHeap ---
[90, 70, 80, 30, 60, 50]: True
[50, 40, 30, 45, 10]:     False
[10, 20, 30]:             False
[7]:                      True
[]:                       True

--- B3: HeapSort ---
After BuildMaxHeap: [20, 12, 15, 5, 8, 3, 1]  IsMaxHeap: True
After HeapSort:     [1, 3, 5, 8, 12, 15, 20]

--- B4: TopK ---
TopK([42, 17, 99, 63, 8, 75, 31], 3): 99, 75, 63
*/
