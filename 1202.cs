public class Solution {
    public string SmallestStringWithSwaps(string s, IList<IList<int>> pairs) {
        Dictionary<int, List<int>> adj = new();
        bool[] visited = new bool[s.Length];
        foreach(var pair in pairs)
        {
            adj.TryAdd(pair[0], new List<int>());
            adj.TryAdd(pair[1], new List<int>());
            adj[pair[0]].Add(pair[1]);
            adj[pair[1]].Add(pair[0]);
        }
        StringBuilder str = new StringBuilder(s);
        for(int i = 0;i<s.Length;i++)
        {
            if(visited[i]) continue;

            Queue<int> queue = new();
            List<int> vertices = new();
            List<char> chars = new();
            vertices.Add(i);
            chars.Add(s[i]);
            visited[i] = true;
            queue.Enqueue(i);
            while(queue.Count>0)
            {
                var temp = queue.Dequeue();
                if(adj.TryGetValue(temp, out var nodes))
                foreach(var v in adj[temp])
                {
                    if(visited[v]) continue;
                    visited[v] = true;
                    chars.Add(s[v]);
                    vertices.Add(v);
                    queue.Enqueue(v);
                }
            }

            vertices = vertices.OrderBy(x=>x).ToList();
            chars = chars.OrderBy(x=>x).ToList();
            for(int j = 0;j<vertices.Count();j++)
            {
                str[vertices[j]] = chars[j];
            }
        }

        return str.ToString();
    }
}1
