public class Solution {
    public bool hasDuplicate(int[] nums) {        
        var hashSet = new HashSet<int>();
        for (var i = 0; i < nums.Length ; i++){
            if(!hashSet.Add(nums[i])){
                return true;
            }            
        }
        return false;
    }
}