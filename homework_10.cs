/*
============================================================
HOMEWORK 10 SOLUTION: Minimum Spanning Trees
============================================================

Vertices: 0 Ephraim, 1 Manti, 2 Spring City, 3 Mt. Pleasant, 4 Moroni, 5 Gunnison
Edges: 0-1 7, 0-2 9, 0-3 14, 0-4 12, 1-4 15, 1-5 20, 2-3 5, 2-4 13, 3-4 10, 4-5 25

PART A

A1. A spanning tree is a set of edges that connects EVERY vertex, with no
    cycles. A minimum spanning tree is the spanning tree whose edges add up
    to the smallest total cost.

A2. 6 vertices, so the MST has 5 edges.
    A tree with V vertices always has V - 1 edges: start with one vertex, and
    each edge you add brings in exactly one new vertex. Fewer edges would
    leave a vertex out; more edges would make a cycle.

A3. Prim's starting at Ephraim (0)
    Step  Towns connected     Cheapest edge leaving them   Cost  Total
    1     {0}                 0-1 (Ephraim-Manti)          7     7
    2     {0,1}               0-2 (Ephraim-Spring City)    9     16
    3     {0,1,2}             2-3 (Spring City-Mt.Pleasant) 5    21
    4     {0,1,2,3}           3-4 (Mt. Pleasant-Moroni)    10    31
    5     {0,1,2,3,4}         1-5 (Manti-Gunnison)         20    51
    MST edges: 0-1, 0-2, 2-3, 3-4, 1-5.  Total cost: 51

A4. Prim's starting at Gunnison (5)
    Step  Edge added   Cost  Total
    1     5-1          20    20
    2     1-0          7     27
    3     0-2          9     36
    4     2-3          5     41
    5     3-4          10    51
    The ORDER is different, but the edges and the total (51) are the same.
    Every edge cost is different here, so there is only one MST. Prim's finds
    it from any starting town; only the order of the steps changes.

A5. Each step needs the CHEAPEST edge leaving the connected towns.
    A priority queue gives the cheapest edge in O(log E). Without it, every
    step would have to look through all the edges to find the cheapest one,
    which is O(E) per step, or O(V x E) in total.

A6. MST route from Ephraim to Moroni: 0 -> 2 -> 3 -> 4,
    cost 9 + 5 + 10 = 24. The direct edge 0-4 costs only 12.
    The MST makes the TOTAL cost of all cable as small as possible. It does
    not try to make each trip between two towns short. For the cheapest
    route between two towns you need a shortest-path algorithm (Dijkstra).

B5. Prim with a priority queue of edges: O(E log E), which is the same as
    O(E log V). Every edge can go into the queue once (from each side), and
    each Enqueue or Dequeue costs O(log E) because the queue is a heap.
============================================================
*/

using System;
using System.Collections.Generic;

// ---------- B1 ----------
class Edge
{
    public int To;
    public int Weight;
    public Edge(int to, int weight) { To = to; Weight = weight; }
}

class MstEdge
{
    public int From;
    public int To;
    public int Weight;
    public MstEdge(int from, int to, int weight) { From = from; To = to; Weight = weight; }
}

class WeightedGraph
{
    private Dictionary<int, List<Edge>> adj = new Dictionary<int, List<Edge>>();

    public int VertexCount => adj.Count;

    public void AddVertex(int v)
    {
        if (!adj.ContainsKey(v))
            adj[v] = new List<Edge>();
    }

    public void AddEdge(int u, int v, int weight)
    {
        AddVertex(u);
        AddVertex(v);
        adj[u].Add(new Edge(v, weight));
        adj[v].Add(new Edge(u, weight));
    }

    public void Print()
    {
        List<int> keys = new List<int>(adj.Keys);
        keys.Sort();
        foreach (int k in keys)
        {
            List<string> parts = new List<string>();
            foreach (Edge e in adj[k])
                parts.Add(e.To + "(" + e.Weight + ")");
            Console.WriteLine("  " + k + " -> " + string.Join(", ", parts));
        }
    }

    // ---------- B2: Prim's algorithm ----------
    public List<MstEdge> Prim(int start)
    {
        List<MstEdge> result = new List<MstEdge>();
        if (!adj.ContainsKey(start))
            return result;

        HashSet<int> visited = new HashSet<int>();
        PriorityQueue<MstEdge, int> pq = new PriorityQueue<MstEdge, int>();

        // 1. Mark start, add every edge leaving it
        visited.Add(start);
        foreach (Edge e in adj[start])
            pq.Enqueue(new MstEdge(start, e.To, e.Weight), e.Weight);

        // 2. Keep taking the cheapest edge
        while (pq.Count > 0)
        {
            MstEdge cheapest = pq.Dequeue();

            if (visited.Contains(cheapest.To))
                continue;                       // would make a cycle, skip

            result.Add(cheapest);
            visited.Add(cheapest.To);

            foreach (Edge e in adj[cheapest.To])
            {
                if (!visited.Contains(e.To))
                    pq.Enqueue(new MstEdge(cheapest.To, e.To, e.Weight), e.Weight);
            }
        }
        return result;
    }
}

class Program
{
    static string[] towns = { "Ephraim", "Manti", "Spring City", "Mt. Pleasant", "Moroni", "Gunnison", "Fairview" };

    static WeightedGraph BuildTowns()
    {
        WeightedGraph g = new WeightedGraph();
        g.AddEdge(0, 1, 7);
        g.AddEdge(0, 2, 9);
        g.AddEdge(0, 3, 14);
        g.AddEdge(0, 4, 12);
        g.AddEdge(1, 4, 15);
        g.AddEdge(1, 5, 20);
        g.AddEdge(2, 3, 5);
        g.AddEdge(2, 4, 13);
        g.AddEdge(3, 4, 10);
        g.AddEdge(4, 5, 25);
        return g;
    }

    // Prints the edges, the total, and checks that every town is connected
    static void ShowMst(string title, List<MstEdge> mst, int vertexCount)
    {
        Console.WriteLine(title);
        int total = 0;
        foreach (MstEdge e in mst)
        {
            Console.WriteLine("  " + towns[e.From] + " - " + towns[e.To] + ": " + e.Weight);
            total += e.Weight;
        }

        if (mst.Count < vertexCount - 1)
            Console.WriteLine("  The graph is not connected, so there is no spanning tree.");
        else
            Console.WriteLine("  Total cost: " + total + " (" + mst.Count + " edges)");
        Console.WriteLine();
    }

    static void Main()
    {
        WeightedGraph g = BuildTowns();
        Console.WriteLine("Town graph:");
        g.Print();
        Console.WriteLine();

        // B3
        ShowMst("Prim(0), start at Ephraim:", g.Prim(0), g.VertexCount);
        ShowMst("Prim(5), start at Gunnison:", g.Prim(5), g.VertexCount);

        // B4
        WeightedGraph g2 = BuildTowns();
        g2.AddVertex(6);
        ShowMst("Prim(0) with Fairview (6) added and no cable to it:", g2.Prim(0), g2.VertexCount);

    }
}

/*
Expected output:

Town graph:
  0 -> 1(7), 2(9), 3(14), 4(12)
  1 -> 0(7), 4(15), 5(20)
  2 -> 0(9), 3(5), 4(13)
  3 -> 0(14), 2(5), 4(10)
  4 -> 0(12), 1(15), 2(13), 3(10), 5(25)
  5 -> 1(20), 4(25)

Prim(0), start at Ephraim:
  Ephraim - Manti: 7
  Ephraim - Spring City: 9
  Spring City - Mt. Pleasant: 5
  Mt. Pleasant - Moroni: 10
  Manti - Gunnison: 20
  Total cost: 51 (5 edges)

Prim(5), start at Gunnison:
  Gunnison - Manti: 20
  Manti - Ephraim: 7
  Ephraim - Spring City: 9
  Spring City - Mt. Pleasant: 5
  Mt. Pleasant - Moroni: 10
  Total cost: 51 (5 edges)

Prim(0) with Fairview (6) added and no cable to it:
  Ephraim - Manti: 7
  Ephraim - Spring City: 9
  Spring City - Mt. Pleasant: 5
  Mt. Pleasant - Moroni: 10
  Manti - Gunnison: 20
  The graph is not connected, so there is no spanning tree.

*/
