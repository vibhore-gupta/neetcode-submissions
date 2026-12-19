public class Solution {
    public bool IsValidSudoku(char[][] board) {
        if(board.Length != 9){
            return false;
        }

        for (var i = 0;i<board.Length;i++){
            if(board[i].Length !=9) return false;
        }
        
        var map = InitializeMap();

        for (var i = 0;i<board.Length;i++){
            for (var j=0;j<board[i].Length;j++){
                var value = board[i][j];

                if(value == '.') continue;

                if(!map.TryGetValue(value, out int val) || val > 0){
                    return false;
                }

                map[value] += 1;
            }
            map = InitializeMap();
        }

        map = InitializeMap();
        for (var i = 0;i<board.Length;i++){
            for (var j=0;j<board[i].Length;j++){
                var value = board[j][i];

                if(value == '.') continue;

                if(!map.TryGetValue(value, out int val) || val > 0){
                    return false;
                }

                map[value] += 1;
            }
            map = InitializeMap();
        }
        map = InitializeMap();
        for (var a=0;a<7;a= a+3){
            for(var k= 0; k<7;k= k+3){
                for (var i = 0 + k;i<3+k;i++){
                    for (var j=0 + a;j<3+a;j++){
                        var value = board[i][j];

                        if(value == '.') continue;

                        if(!map.TryGetValue(value, out int val) || val > 0){
                            return false;
                        }

                        map[value] += 1;
                    }
                }
                map = InitializeMap();
            }
        }
        
        return true;        
    }

    private Dictionary<char, int> InitializeMap(){
        var map = new Dictionary<char, int>();
        map.Add('1', 0);
        map.Add('2', 0);
        map.Add('3', 0);
        map.Add('4', 0);
        map.Add('5', 0);
        map.Add('6', 0);
        map.Add('7', 0);
        map.Add('8', 0);
        map.Add('9', 0);
        return map;
    }
}
