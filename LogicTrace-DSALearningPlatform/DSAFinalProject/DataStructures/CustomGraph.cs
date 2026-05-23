using System;
using System.Collections.Generic;

namespace DSAFinalProject.DataStructures
{
    public class CustomGraph
    {
        private Dictionary<int, List<int>> adjacencyList;
        private bool isDirected;

        public int VertexCount => adjacencyList.Count;
        public Dictionary<int, List<int>> AdjacencyList => adjacencyList;

        public CustomGraph(bool directed = false)
        {
            adjacencyList = new Dictionary<int, List<int>>();
            isDirected = directed;
        }

        public void AddVertex(int vertex)
        {
            if (!adjacencyList.ContainsKey(vertex))
                adjacencyList[vertex] = new List<int>();
        }

        public void AddEdge(int source, int destination)
        {
            if (!adjacencyList.ContainsKey(source))
                AddVertex(source);

            if (!adjacencyList.ContainsKey(destination))
                AddVertex(destination);

            adjacencyList[source].Add(destination);

            if (!isDirected)
                adjacencyList[destination].Add(source);
        }

        public void RemoveVertex(int vertex)
        {
            if (!adjacencyList.ContainsKey(vertex))
                return;

            adjacencyList.Remove(vertex);

            foreach (var kvp in adjacencyList)
                kvp.Value.Remove(vertex);
        }

        public void RemoveEdge(int source, int destination)
        {
            if (adjacencyList.ContainsKey(source))
                adjacencyList[source].Remove(destination);

            if (!isDirected && adjacencyList.ContainsKey(destination))
                adjacencyList[destination].Remove(source);
        }

        public bool HasEdge(int source, int destination)
        {
            return adjacencyList.ContainsKey(source) &&
                   adjacencyList[source].Contains(destination);
        }

        public List<int> GetNeighbors(int vertex)
        {
            if (adjacencyList.ContainsKey(vertex))
                return new List<int>(adjacencyList[vertex]);
            return new List<int>();
        }

        public List<int> BreadthFirstSearch(int startVertex)
        {
            List<int> result = new List<int>();
            if (!adjacencyList.ContainsKey(startVertex))
                return result;

            HashSet<int> visited = new HashSet<int>();
            Queue<int> queue = new Queue<int>();

            visited.Add(startVertex);
            queue.Enqueue(startVertex);

            while (queue.Count > 0)
            {
                int current = queue.Dequeue();
                result.Add(current);

                foreach (int neighbor in adjacencyList[current])
                {
                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }

            return result;
        }

        public List<int> DepthFirstSearch(int startVertex)
        {
            List<int> result = new List<int>();
            if (!adjacencyList.ContainsKey(startVertex))
                return result;

            HashSet<int> visited = new HashSet<int>();
            DFSRecursive(startVertex, visited, result);
            return result;
        }

        private void DFSRecursive(int vertex, HashSet<int> visited, List<int> result)
        {
            visited.Add(vertex);
            result.Add(vertex);

            foreach (int neighbor in adjacencyList[vertex])
            {
                if (!visited.Contains(neighbor))
                    DFSRecursive(neighbor, visited, result);
            }
        }

        public void Clear()
        {
            adjacencyList.Clear();
        }

       
        public int CountConnectedComponents()
        {
            if (adjacencyList.Count == 0)
                return 0;

            HashSet<int> visited = new HashSet<int>();
            int components = 0;

            foreach (int vertex in adjacencyList.Keys)
            {
                if (!visited.Contains(vertex))
                {
                    components++;
                    BFSComponent(vertex, visited);
                }
            }

            return components;
        }

        private void BFSComponent(int start, HashSet<int> visited)
        {
            Queue<int> queue = new Queue<int>();
            visited.Add(start);
            queue.Enqueue(start);

            while (queue.Count > 0)
            {
                int current = queue.Dequeue();

                foreach (int neighbor in adjacencyList[current])
                {
                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }
        }
    }
}