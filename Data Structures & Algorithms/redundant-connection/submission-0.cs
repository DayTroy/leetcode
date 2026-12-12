public class Solution {
    public int[] FindRedundantConnection(int[][] edges) {
        Dictionary<int, List<int>> graph = new();
        int n = edges.Length;

        for (int i = 1; i <= n; i++) {
            graph[i] = new List<int>();
        }


        foreach (var edge in edges) {
            int u = edge[0];
            int v = edge[1];
            
            var visited = new HashSet<int>();
            if (HasCycle(u, v, graph, visited)) {
                return edge;
            }
            
            graph[u].Add(v);
            graph[v].Add(u);
        }
        
        return new int[0];
    }

    private bool HasCycle(int curr, int target, Dictionary<int, List<int>> graph, HashSet<int> visited) {
        if (curr == target) return true;

        visited.Add(curr);

        foreach (int neighbor in graph[curr]) {
            if (!visited.Contains(neighbor)) {
                if (HasCycle(neighbor, target, graph, visited)) {
                    return true;
                }
            }
        }
        
        return false;
    }
}
