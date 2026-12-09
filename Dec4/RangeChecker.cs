//                                 Generic Range Checker



// Today's challenge focuses on **generics,** `IComparable<T>`**, comparison logic, and boundary testing**.

//                                       Scenario

// You are developing a reusable validation utility. Other parts of the application 
// need to check whether a value falls within a specified range.

// The utility should work with different comparable types, such as integers, decimals, and strings

//                                     Requirements

// 1. The method must support types implementing `IComparable<T>`.
// 2. A value equal to the minimum or maximum must be considered inside the range.
// 3. A value smaller than the minimum or greater than the maximum must return `false`.
// 4. If the minimum is greater than the maximum, throw `ArgumentException`.
// 5. Do not use sorting or convert values to strings or numbers to perform comparisons.




public static class RangeChecker
{
    public static bool IsWithinRange<T>(T value, T minimum, T maximum) where T : IComparable<T>
    {
        if(minimum.CompareTo(maximum) > 0)
        {
            throw new ArgumentException("minimum can not be greater than maximum");
        }
        
        if(value.CompareTo(minimum) >= 0 && value.CompareTo(maximum) <= 0)
        {
            return true;

        }else if(value.CompareTo(minimum) < 0 && value.CompareTo(maximum) > 0)
        {
            return false;
            
        }
        

        return value.CompareTo(minimum) > 0 && value.CompareTo(maximum) < 0;
    }
}