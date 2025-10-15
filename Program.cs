public class Solution {
public int FindClosest(int x, int y, int z)
{
    // 1. 輸入
    // 先算 x 到 z 的距離
    int dX = x - z;
    int dY = y - z;

    // 2. 判斷
    // 距離的正確值
    if (dX < 0) dX = -dX;
    if (dY < 0) dY = -dY;

    // 3. 輸出
    if (dX < dY)
    {
        return 1;
    }
    else if (dX > dY)
    {
        return 2;
    }
    else
    {
        return 0;
    }
}