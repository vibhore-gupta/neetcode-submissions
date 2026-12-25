public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
        Array.Sort(nums);
        var result = new List<List<int>>();
        var set = new HashSet<Tuple<int, int, int>>();

        for(var i=0;i<nums.Length;i++){
            var complement = 0 - nums[i];

            var left = i+1;
            var right = nums.Length - 1;

            while(left < right){
                if (complement == nums[left] + nums[right]){
                    var triplet = Tuple.Create(nums[i], nums[left], nums[right]);
                    set.Add(triplet);
                    left++;
                    right--;
                }
                else if(complement < nums[left] + nums[right]){
                    right--;
                }
                else{
                    left++;
                }
            }
        }

        foreach (var triplet in set){
            result.Add(new List<int>{triplet.Item1, triplet.Item2, triplet.Item3});
        }

        return result;      
    }
}
