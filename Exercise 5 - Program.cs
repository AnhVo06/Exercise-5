using System;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

internal class Program
{
    private static void Main(string[] args)
    {
        //▸Create a random integer values array, then create functions that:
        Random rand = new Random();
        int[] arr = new int[10];
        for (int i = 0; i < arr.Length; i++)
            arr[i] = rand.Next(1, 100);
        Console.WriteLine("Random array: ");
        foreach (int num in arr)
        {
            Console.Write(num + " ");
        }
        //1.to calculate the average value of array elements.
        Console.WriteLine($"\nThe average of the array is: ");
        Console.WriteLine(AvgValue(arr));
       
        //2.to test if an array contains a specific value.
        Console.WriteLine("\nEnter a number to search: ");
        int value = int.Parse(Console.ReadLine());
        bool found = ContainsValue(arr, value);
        if (found)
            Console.WriteLine($"The array has {value}");
        else Console.WriteLine($"The array doesn't have {value}");
        
        //3.to find the index of an array element.
        Console.WriteLine("\nEnter a number to find: ");
        int value3 = int.Parse(Console.ReadLine());
        bool found3 = ContainsValue(arr, value3);
        FindIndex(arr, value3);
       
        //4.to remove a specific element from an array.
        Console.WriteLine("\nEnter the element you want to remove:");
        int value4 = int.Parse(Console.ReadLine());
        RemoveElements(arr, value4);
       
        //5.to find the maximum and minimum value of an array.
        Console.WriteLine("\nThe max and min value of an array are: ");
        MaxMin(arr);
        
        //6.to reverse an array of integer values.
        Console.WriteLine("\nReversed array: ");
        Reverse(arr);
        foreach (int num in arr)
        {
            Console.Write(num + " ");
        }
        
        //7.to find duplicate values in an array of values.
        Console.WriteLine("\nThe duplicate values in an array: ");
        int count;
        int value7 = FindDupValues(arr, out count);
        if (value7 != -1)
            Console.WriteLine($"{value7} and it was duplicated {count} times");
        else Console.WriteLine("No duplicates found");
        
        //8.to remove duplicate elements from an array.
        arr = RemoveDuplicates(arr);
        Console.WriteLine("\nArray after removing duplicates: \n" + string.Join(" ", arr));
        //▸Create a C# program that
        //- requests 10 integers from the user and orders them by implementing 
        //the bubble sort algorithm.
        //- Request a sentence from the user, then ask to enter a word. 
        //Search if the word appears in the phrase using the linear search algorithm.

        //Bubble Sort
        int[] numbers = new int[10];
        Console.WriteLine("Enter 10 intergers:");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write($"Number {i + 1}: ");
            numbers[i] = int.Parse(Console.ReadLine());
        }
        Console.WriteLine("\nArray after sorted:");
        BubbleSort(numbers);
        Console.WriteLine(string.Join(" ", numbers));

        //Linear Search
        Console.WriteLine("Enter a sentence: ");
        string sentence = Console.ReadLine();
        string[] words = sentence.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Console.WriteLine("Enter a word to search: ");
        string searchword = Console.ReadLine();
        bool search = LinearSearch(words, searchword);
        if (search)
        {
            Console.WriteLine($"{searchword} is in the sentence");
        }
        else
        {
            Console.WriteLine($"{searchword} is not in the sentence");
        }
    }
    //1.to calculate the average value of array elements.
    static double AvgValue(int[] arr)
    {
        return arr.Length == 0 ? 0 : arr.Average();
    }
    //2.to test if an array contains a specific value.
    static bool ContainsValue(int[] arr, int value)
    {
        return arr.Contains(value) ? true : false;
    }
    //3.to find the index of an array element.
    static void FindIndex(int[] arr, int value)
    {
        int Index = Array.IndexOf(arr, value);
        if (Index == -1)
        {
            Console.WriteLine($"The array doesn't have {value}");
            return;
        }
        Console.WriteLine($"The index of {value}:");
        while (Index != -1)
        {
            Console.Write(Index + " ");
            Index = Array.IndexOf(arr, value, Index + 1);
        }

    }
    //4.to remove a specific element from an array.
    static void RemoveElements(int[] arr, int value)
    {
        int[] NewArray = arr.Where(arr => arr != value).ToArray();
        Console.WriteLine("The new array contains: ");
        foreach (int i in NewArray)
        {
            Console.Write(i + " ");
        }
    }
    //5.to find the maximum and minimum value of an array.
    static void MaxMin(int[] arr)
    {
        int Max = arr.Max();
        Console.WriteLine($"Max: {Max}");
        int Min = arr.Min();
        Console.WriteLine($"Min: {Min}");
    }
    //6.to reverse an array of integer values.
    static int[] Reverse(int[] arr)
    {
        Array.Reverse(arr);
        return arr;
    }
    //7.to find duplicate values in an array of values.
    static int FindDupValues(int[] arr, out int count)
    {
        count = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            for(int j = i + 1; j < arr.Length; j++)
            {
                if (arr[i] == arr[j])
                {
                    count += 1;
                    return arr[i];
                }
            }
        }
        return -1;
    }
    //8.to remove duplicate elements from an array.
    static int[] RemoveDuplicates(int[] arr)
    {
        return arr.Distinct().ToArray();
    }
    //▸Create a C# program that
    //- requests 10 integers from the user and orders them by implementing 
    //the bubble sort algorithm.
    //- Request a sentence from the user, then ask to enter a word. 
    //Search if the word appears in the phrase using the linear search algorithm.
    
    //Bubble Sort
    static void BubbleSort(int[] arr)
    {
        int n = arr.Length;
        for (int i=0; i<n-1; i++)
        {
            bool swapped = false;
            for (int j=0; j<n-i-1; j++)
            {
                if (arr[j] > arr[j+1])
                {
                    int swap = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = swap;
                    swapped = true;
                }
            }
            if (!swapped)
                break;
        }      
    }
    //Linear Search
    static bool LinearSearch(string[] words, string target)
    {
        for (int i = 0; i < words.Length; i++)
        {
            if (words[i].Equals(target, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }
}

