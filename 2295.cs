public class Solution {
    public int[] ArrayChange(int[] nums, int[][] operations) {
        var trans = new Dictionary<int, int>();
        int m = operations.Length;
        for (int i = m - 1; i >= 0; --i) {
            int x = operations[i][0], y = operations[i][1];
            trans[x] = trans.ContainsKey(y) ? trans[y] : y;
        }

        for (int i = 0; i < nums.Length; i++) {
            if (trans.ContainsKey(nums[i])) {
                nums[i] = trans[nums[i]];
            }
        }
        return nums;
    }
}
