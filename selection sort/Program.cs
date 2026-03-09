using System;
public class Program
{
    public static void Main()
    {
        int[] arr = { 64, 25, 12, 22, 11 };
        Console.WriteLine("Before sorting: ");
        foreach (int num in arr)
            Console.Write(num + " ");
        for(int i=0; i<arr.Length-1; i++)
        {
            int minIndex = i;
            for(int j=i+1; j<arr.Length; j++)
            {
                if (arr[j] < arr[minIndex])
                {
                    minIndex = j;
                }
            }
            int temp = arr[minIndex];
            arr[minIndex] = arr[i];
            arr[i] = temp;
        }
        Console.WriteLine("\n After sorting: ");
        foreach (int num in arr)
            Console.Write(num + " ");
    }
}