public class Solution
{
    public int SecondHighest(string s) => s
        .Where(char.IsDigit)
        .Select(c => c - '0')
        .Distinct()
        .OrderDescending()
        .Skip(1)
        .FirstOrDefault(-1);
}
