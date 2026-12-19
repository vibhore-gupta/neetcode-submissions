public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        var product = 1;
        var zeroCount = 0;

        foreach (var n in nums){
            if (n == 0){
                zeroCount++;
            }
            else{
                product *= n;
            }
        }

        if(zeroCount > 1){
            return new int[nums.Length];
        }
        var result = new int[nums.Length];
        for(var i=0;i<nums.Length;i++){
            if(zeroCount > 0){
                if (nums[i] == 0){
                    result[i] = product;
                }
                else{
                    result[i] = 0;
                }
            }
            else{
                result[i] = product/nums[i];
            }
        }

        return result;        
    }
}
