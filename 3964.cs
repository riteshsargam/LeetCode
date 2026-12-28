public class Solution {
    private static int Hole(int length) => length <= 0 
        ? 0
        : length / 3 + (length % 3 == 0 ? 0 : 1);   

    private static IEnumerable<(int from, int to)> Ranges(int[] lights) => lights
        .Select((v, i) => (v, i))
        .Where(p => p.v > 0)
        .Select(p => (from : p.i - p.v, to : p.i + p.v ))
        .OrderBy(p => p.from);
    
    public int MinLights(int[] lights) {
        var result = 0;
        var prior = 0;

        foreach (var (left, right) in Ranges(lights)) {
            result += Hole(left - prior);

            prior = Math.Max(prior, right + 1);
        }

        return result + Hole(lights.Length - prior);
    }
}
