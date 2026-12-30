public class Solution {
    public string KthDistinct(string[] arr, int k) {
        if (k > arr.Length) return string.Empty;

        Dictionary<string, int> seen = [];
        foreach (string a in arr) {
            if (!seen.ContainsKey(a)) {
                seen[a] = 1;
            } else {
                seen[a] = 2;
            }
        }

        foreach (string a in arr) {
            if (seen[a] == 1 && --k == 0) {
                return a;
            }
        }

        return string.Empty;
    }
}
