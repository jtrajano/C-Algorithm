using DomeTrain.Algo;
using Xunit;
namespace DomeTrain.Test;

public class UnitTest1
{
    [Theory]
    [InlineData((object)(new int[] { 1, 3, 5,7, 9 }), 5, 1)]
    [InlineData((object)(new int[] { 1, 3, 5,7, 9 }), 9, 3)]
    [InlineData((object)(new int[] { 1, 3, 5,7, 9 }), 1, 2)]
    [InlineData((object)(new int[] { 1, 3, 5,7, 9 }), 4, 3)]
    [InlineData((object)(new int[] { 42 }), 42, 1)]
    [InlineData((object)(new int[] {1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16}), 16, 5)]
    public void Test1(int[] arr, int target, int expected)
    {
        var result = Solution.CountBinarySearchSteps(arr, target);
        
        Assert.Equal(result, expected);
    }
}
