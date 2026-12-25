public class Solution {
    public int[] TwoSum(int[] numbers, int target) {

        if (numbers.Length == 0) return new int[0];        

        for (var i=0;i<numbers.Length;i++){
            var complement = target - numbers[i];            
            var left = i+1;
            var right = numbers.Length - 1;

            while(left <= right){                
                var mid = left + (right-left)/2;

                if(complement == numbers[mid]){
                    return new int[] {i+1, mid+1};
                }

                if (complement < numbers[mid]){
                    right = mid-1;
                }
                else{
                    left = mid+1;
                }
            }
        }        
        return new int[0];
    }
}
