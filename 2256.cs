public class Solution {
    public int MinimumAverageDifference(int[] nums) {
        if(nums.Length<2) return 0;

        long dSum = 0; // default sum

        foreach(int n in nums)
        {
            dSum+=n;
        }

        long min = int.MaxValue;
        int index=0;
        long cSum = 0; // we'll use this to calculate the sum and average for the initial nums

        for(int i=0;i<nums.Length;i++)
        {
            cSum+=nums[i];
            dSum-=nums[i];

            var x = (nums.Length-i-1) <= 0 ? 0 : dSum/(nums.Length-i-1);

            var cal=Math.Abs((cSum/(i+1)) - x);
            if(cal<min)
            {
                min=cal;
                index=i;
            }
        }

        return index;

    }
}
