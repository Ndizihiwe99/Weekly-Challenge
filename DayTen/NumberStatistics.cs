//                         Find the Second Largest Number




// Today's challenge focuses on array traversal, comparison logic, 
// nullable value types, and unit testing.

//                                Scenario

// You are building a small statistics utility. It receives an array
// of integers and must find the second-largest distinct number.

//                               Requirements

// 1. Return the second-largest distinct number in the array.
// 2. If the array contains fewer than two distinct numbers, return `null`.
// 3. Negative numbers must be supported.
// 4. If the array is `null`, throw `ArgumentNullException`.
// 5. Do not sort the array. Find the answer by traversing it.


public static class NumberStatistics
{
    public static int? FindSecondLargest(int[] numbers)
    {
        if(numbers == null)
        {
            throw new ArgumentNullException("array can not be null");
        }

        if(numbers.Length == 0)
        {
            return null;
        }
      
        int? largest = null;
        int? secondLargest = null;

        foreach(int num in numbers)
        {
            if(largest == null || num > largest)
            {
                secondLargest = largest;
                largest = num;
            } else if(num < largest && (secondLargest == null || num > secondLargest))
            {
                secondLargest = num;
            }
        }
        return secondLargest;
    }
}