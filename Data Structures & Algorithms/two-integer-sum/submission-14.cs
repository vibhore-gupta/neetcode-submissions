public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        if (nums.Length == 0) return new int[0];

        var items = new List<int[]>();
        for(var idx=0;idx<nums.Length;idx++){
            items.Add(new int [] {nums[idx], idx});
        }

        items.Sort((a, b) => a[0].CompareTo(b[0]));
        var i=0;
        var j= nums.Length-1;
           
        while(i<j){
            if(items[i][0]+items[j][0] < target){
                i++;
            }
            else if(items[i][0]+items[j][0]> target){
                j--;
            }
            else{
                return new int[]{
                    Math.Min(items[i][1], items[j][1]),
                    Math.Max(items[i][1], items[j][1])
                };
            }            
        }
        return new int[0];
    }
}
