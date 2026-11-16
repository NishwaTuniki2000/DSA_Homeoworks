/*
============================================================
HOMEWORK 9 SOLUTION: Graphs
============================================================

PART A: Graph built with
AddEdge(0,1), AddEdge(0,4), AddEdge(1,2), AddEdge(1,3), AddEdge(2,3), AddEdge(3,4), AddEdge(4,5)

A1. Adjacency list
    0 -> [1, 4]
    1 -> [0, 2, 3]
    2 -> [1, 3]
    3 -> [1, 2, 4]
    4 -> [0, 3, 5]
    5 -> [4]

A2. Adjacency matrix
         0  1  2  3  4  5
    0 [  0  1  0  0  1  0 ]
    1 [  1  0  1  1  0  0 ]
    2 [  0  1  0  1  0  0 ]
    3 [  0  1  1  0  1  0 ]
    4 [  1  0  0  1  0  1 ]
    5 [  0  0  0  0  1  0 ]
    It has 14 ones. E = 7, and each edge u-v sets two cells
    (matrix[u, v] and matrix[v, u]), so 2 x 7 = 14.

A3. Degrees: 0 -> 2, 1 -> 3, 2 -> 2, 3 -> 3, 4 -> 3, 5 -> 1
    2 + 3 + 2 + 3 + 3 + 1 = 14 = 2 x E.

A4. BFS from 0
    Step   Take out   Added to queue   Queue after
    Start  -          0                [0]
    1      0          1, 4             [1, 4]
    2      1          2, 3             [4, 2, 3]
    3      4          5                [2, 3, 5]
    4      2          (none new)       [3, 5]
    5      3          (none new)       [5]
    6      5          (none new)       []
    BFS order: 0, 1, 4, 2, 3, 5

A5. DFS from 0
    0 -> 1 -> 2 -> 3 -> 4 -> 5, then go back up.
    DFS order: 0, 1, 2, 3, 4, 5
    Call stack when 5 (the deepest) is visited: 0, 1, 2, 3, 4, 5

A6. Shortest path from 2 to 5: 2 -> 3 -> 4 -> 5 (3 edges).
    BFS finds it. BFS goes level by level, so the first time it reaches a
    vertex, it got there with the fewest edges. DFS can find a longer path
    first (for example 2 -> 1 -> 0 -> 4 -> 5).

A7. One cycle: 1 -> 2 -> 3 -> 1
    (Another: 0 -> 1 -> 3 -> 4 -> 0)

A8. After RemoveVertex(3):
    0 -> [1, 4]
    1 -> [0, 2]
    2 -> [1]
    4 -> [0, 5]
    5 -> [4]
    Yes, it is still connected: 2 - 1 - 0 - 4 - 5 reaches every vertex.

A9. Use an adjacency list.
    Matrix: 10,000 x 10,000 = 100,000,000 cells, almost all of them 0.
    List: about 10,000 vertices + 10,000 x 30 = 300,000 entries.
    The list uses far less memory, and getting a student's friends is fast.

B-Written: Big O
    AddVertex     O(1)
    AddEdge       O(degree)   (we check for a duplicate with Contains)
    HasEdge       O(degree)
    RemoveEdge    O(degree)
    RemoveVertex  O(V + E) worst case
    Print         O(V log V + E)   (sorting the keys, then printing every list)
    BFS           O(V + E)
    DFS           O(V + E)
    ShortestPath  O(V + E)
    CountPieces   O(V log V + E)   (O(V + E) without sorting the keys)
    HasCycle      O(V + E)
============================================================
*/

using System;
using System.Collections.Generic;

class Graph
{
    private Dictionary<int, List<int>> adj = new Dictionary<int, List<int>>();

    // ---------- Creation ----------

    public void AddVertex(int v)
    {
        if (!adj.ContainsKey(v))
            adj[v] = new List<int>();
    }

    public void AddEdge(int u, int v)
    {
        if (u == v)
            return;                         // no edge from a vertex to itself
        AddVertex(u);
        AddVertex(v);
        if (adj[u].Contains(v))
            return;                         // edge already exists
        adj[u].Add(v);
        adj[v].Add(u);
    }

    public bool HasEdge(int u, int v)
    {
        return adj.ContainsKey(u) && adj[u].Contains(v);
    }

    // ---------- Deletion ----------

    public void RemoveEdge(int u, int v)
    {
        if (!adj.ContainsKey(u) || !adj.ContainsKey(v))
            return;
        adj[u].Remove(v);
        adj[v].Remove(u);
    }

    public void RemoveVertex(int v)
    {
        if (!adj.ContainsKey(v))
            return;
        foreach (int n in adj[v])
            adj[n].Remove(v);               // first: take v out of neighbor lists
        adj.Remove(v);                      // then: remove v
    }

    public void Print()
    {
        foreach (int k in SortedVertices())
            Console.WriteLine("  " + k + " -> [" + string.Join(", ", adj[k]) + "]");
    }

    private List<int> SortedVertices()
    {
        List<int> keys = new List<int>(adj.Keys);
        keys.Sort();
        return keys;
    }

    // ---------- Traversal ----------

    public List<int> BFS(int start)
    {
        if (!adj.ContainsKey(start))
            return new List<int>();
        return BFSFrom(start, new HashSet<int>());
    }

    // BFS that shares a visited set (CountPieces uses this)
    private List<int> BFSFrom(int start, HashSet<int> visited)
    {
        List<int> order = new List<int>();
        Queue<int> queue = new Queue<int>();

        visited.Add(start);
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            int current = queue.Dequeue();
            order.Add(current);

            foreach (int next in adj[current])
            {
                if (!visited.Contains(next))
                {
                    visited.Add(next);
                    queue.Enqueue(next);
                }
            }
        }
        return order;
    }

    public List<int> DFS(int start)
    {
        List<int> order = new List<int>();
        if (!adj.ContainsKey(start))
            return order;
        DFSVisit(start, new HashSet<int>(), order);
        return order;
    }

    private void DFSVisit(int current, HashSet<int> visited, List<int> order)
    {
        visited.Add(current);
        order.Add(current);

        foreach (int next in adj[current])
        {
            if (!visited.Contains(next))
                DFSVisit(next, visited, order);
        }
    }

    // ---------- Shortest path (BFS + parent dictionary) ----------

    public List<int> ShortestPath(int from, int to)
    {
        List<int> path = new List<int>();
        if (!adj.ContainsKey(from) || !adj.ContainsKey(to))
            return path;

        Dictionary<int, int> parent = new Dictionary<int, int>();
        HashSet<int> visited = new HashSet<int>();
        Queue<int> queue = new Queue<int>();

        visited.Add(from);
        queue.Enqueue(from);

        while (queue.Count > 0)
        {
            int current = queue.Dequeue();
            if (current == to)
                break;

            foreach (int next in adj[current])
            {
                if (!visited.Contains(next))
                {
                    visited.Add(next);
                    parent[next] = current;
                    queue.Enqueue(next);
                }
            }
        }

        if (!visited.Contains(to))
            return path;                    // no path

        int step = to;
        path.Add(step);
        while (step != from)
        {
            step = parent[step];
            path.Add(step);
        }
        path.Reverse();
        return path;
    }

    // ---------- Count pieces ----------

    public int CountPieces()
    {
        HashSet<int> visited = new HashSet<int>();
        int pieces = 0;

        foreach (int v in SortedVertices())
        {
            if (!visited.Contains(v))
            {
                BFSFrom(v, visited);        // marks every vertex in this piece
                pieces++;
            }
        }
        return pieces;
    }

    // ---------- Cycle check (DFS + "came from" rule) ----------

    public bool HasCycle()
    {
        HashSet<int> visited = new HashSet<int>();
        foreach (int v in adj.Keys)
        {
            if (!visited.Contains(v) && HasCycleFrom(v, -1, visited))
                return true;
        }
        return false;
    }

    private bool HasCycleFrom(int current, int cameFrom, HashSet<int> visited)
    {
        visited.Add(current);
        foreach (int next in adj[current])
        {
            if (!visited.Contains(next))
            {
                if (HasCycleFrom(next, current, visited))
                    return true;
            }
            else if (next != cameFrom)
            {
                return true;                // seen before, and not where we came from
            }
        }
        return false;
    }
}

class Program
{
    static string Show(List<int> list)
    {
        if (list.Count == 0)
            return "(empty)";
        return string.Join(", ", list);
    }

    static void Main()
    {
        Graph g = new Graph();
        g.AddEdge(0, 1);
        g.AddEdge(1, 2);
        g.AddEdge(0, 3);
        g.AddEdge(3, 4);
        g.AddEdge(1, 4);
        g.AddEdge(6, 7);
        g.AddEdge(4, 6);
        g.AddEdge(2, 5);
        g.AddEdge(4, 5);
        g.AddVertex(8);

        Console.WriteLine("Test graph:");
        g.Print();
        Console.WriteLine("BFS(0):             " + Show(g.BFS(0)));
        Console.WriteLine("DFS(0):             " + Show(g.DFS(0)));
        Console.WriteLine("BFS(42):            " + Show(g.BFS(42)));
        Console.WriteLine("ShortestPath(0, 7): " + Show(g.ShortestPath(0, 7)));
        Console.WriteLine("ShortestPath(0, 8): " + Show(g.ShortestPath(0, 8)));
        Console.WriteLine("HasEdge(4, 1):      " + g.HasEdge(4, 1));
        Console.WriteLine("CountPieces():      " + g.CountPieces());
        Console.WriteLine("HasCycle():         " + g.HasCycle());
        Console.WriteLine();

        Console.WriteLine("After AddEdge(5, 4) and AddEdge(7, 7) (nothing should change):");
        g.AddEdge(5, 4);
        g.AddEdge(7, 7);
        g.Print();
        Console.WriteLine();

        g.RemoveEdge(1, 4);
        g.RemoveEdge(4, 5);
        Console.WriteLine("After RemoveEdge(1, 4) and RemoveEdge(4, 5):");
        Console.WriteLine("HasCycle():         " + g.HasCycle());
        Console.WriteLine();

        g.RemoveVertex(4);
        Console.WriteLine("After RemoveVertex(4):");
        g.Print();
        Console.WriteLine("CountPieces():      " + g.CountPieces());
    }
}

/*
Expected output:

Test graph:
  0 -> [1, 3]
  1 -> [0, 2, 4]
  2 -> [1, 5]
  3 -> [0, 4]
  4 -> [3, 1, 6, 5]
  5 -> [2, 4]
  6 -> [7, 4]
  7 -> [6]
  8 -> []
BFS(0):             0, 1, 3, 2, 4, 5, 6, 7
DFS(0):             0, 1, 2, 5, 4, 3, 6, 7
BFS(42):            (empty)
ShortestPath(0, 7): 0, 1, 4, 6, 7
ShortestPath(0, 8): (empty)
HasEdge(4, 1):      True
CountPieces():      2
HasCycle():         True

After AddEdge(5, 4) and AddEdge(7, 7) (nothing should change):
  0 -> [1, 3]
  1 -> [0, 2, 4]
  2 -> [1, 5]
  3 -> [0, 4]
  4 -> [3, 1, 6, 5]
  5 -> [2, 4]
  6 -> [7, 4]
  7 -> [6]
  8 -> []

After RemoveEdge(1, 4) and RemoveEdge(4, 5):
HasCycle():         False

After RemoveVertex(4):
  0 -> [1, 3]
  1 -> [0, 2]
  2 -> [1, 5]
  3 -> [0]
  5 -> [2]
  6 -> [7]
  7 -> [6]
  8 -> []
CountPieces():      3
*/
