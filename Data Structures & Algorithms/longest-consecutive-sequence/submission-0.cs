public class Solution {
    public int LongestConsecutive(int[] nums) {
        if(nums.Length == 0) return nums.Length;

        Array.Sort(nums);

        var best = 0;
        var localMax = 1;
        for(var i = 0;i< nums.Length-1;i++){
            if(nums[i+1]-nums[i] == 1){
                localMax++;
            }
            else if (nums[i] == nums[i+1]) continue;
            else{
                best = Math.Max(best, localMax);
                localMax = 1;
            }
        }
        return Math.Max(best, localMax);
    }
}
