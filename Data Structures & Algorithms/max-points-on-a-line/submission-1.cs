public class Solution {
    public int MaxPoints(int[][] points) {
        if(points.Length <= 2){
            return points.Length;
        }

        var currMax = int.MinValue;
        var i = 0;
        var j = 1;
        

        while(i < points.Length -1){
            var dy1 = points[j][1] - points[i][1];
            var dx1 = points[j][0] - points[i][0];
            var count = 2;

            for(var k=0; k<points.Length; k++){                

                if (k == i || k == j){
                    continue;
                }

                var dy2 = points[j][1] - points[k][1];
                var dx2 = points[j][0] - points[k][0];

                if (dy1 * dx2 == dy2 * dx1){
                    count += 1;
                }
            }
            if(count > currMax){
                currMax = count;
            }

            if (j == points.Length -1){
                i += 1;
                j = i+1;
            }
            else{
                j++;
            }
        }

        return currMax;
    }
}
