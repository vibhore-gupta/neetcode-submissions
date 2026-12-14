public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        for (var i=0;i<nums.Length;i++){
            for(var j=0;j<nums.Length;j++){
                if (i!=j && nums[i]+nums[j] == target){
                    if(i<j)return new int [] {i,j};
                    if(j<i)return new int [] {j,i};
                }
            }
        }
        return new int[0];
    }
}
