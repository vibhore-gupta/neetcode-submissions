public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int n = nums.Length;
        var res = new int[n];
        Array.Fill(res, 1);
        var leftRunningProd = 1;
        var rightRunningProd = 1;

        for (var i=0; i< n ;i++){
            if (i == 0){
                leftRunningProd *= 1;
            }
            else{
                leftRunningProd *= nums[i-1];
            }
            res[i] = leftRunningProd;  
        }

        for (var i=n-1; i>=0;i--){
            if (i == n-1){
                rightRunningProd *= 1;
            }
            else{
                rightRunningProd *= nums[i+1];
            }
            res[i] *= rightRunningProd;  
        }
        return res;        
    }
}
