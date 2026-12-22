public class Solution {
    public int LongestConsecutive(int[] nums) {
        if(nums == null || nums.Length == 0 || nums.Length == 1) return nums.Length;

        var set = new HashSet<int>(nums);
        var largest = int.MinValue;

        foreach (var num in set){
            if(!set.Contains(num - 1)){
                var curr = num;
                var count = 1;

                while(set.Contains(curr + 1)){
                    count++;
                    curr++;                    
                }

                largest = Math.Max(count, largest);
            }
        }

        return largest;
    }
}
