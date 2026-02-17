using System;

namespace DomeTrain.Algo;

public class Solution
{
    public static int CountBinarySearchSteps(int[] sortedArray, int target)
    {
        int left = 0;
        int right = sortedArray.Length -1;
        int mid = 0;
        int move = 0;

        while(left <= right)
        {
            move+=1;
            mid =  left + (right - left) / 2;
                
            if(target == sortedArray[mid])
                return move;

            if(target > sortedArray[mid])
                left = mid + 1;
            else
                right = mid - 1;
        }
            
        return move;
    }
}