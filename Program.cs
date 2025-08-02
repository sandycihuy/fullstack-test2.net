using System;

class Program
{
    static void Main(string[] args)
    {
        int[] numbers1={1,2,3,4,5};
        int target1=4;
        Console.WriteLine(FindTarget(numbers1,target1));

        int[] numbers2={2,4,3};
        int target2=4;
        Console.WriteLine(FindTarget(numbers2,target2));

        int[] numbers3={1,5,8,9};
        int target3=2;
        Console.WriteLine(FindTarget(numbers3,target3));
    }
   static string FindTarget(int[] numbers, int target)
    {
    for (int i = 0; i < numbers.Length; i++)
    {
        if (numbers[i] == target)
        {
            return $"Target has been reached in index number {i}";
        }
    }
    return "Target not found in array data";
    }
}