public class Solution {
    public bool hasDuplicate(int[] nums) {        
        for (var i = 0; i < nums.Length ; i++){
            for (var j=0;j<nums.Length;j++){
                if (i != j && nums[i] == nums[j]){
                    return true;
                }
            }
        }
        return false;
    }
}