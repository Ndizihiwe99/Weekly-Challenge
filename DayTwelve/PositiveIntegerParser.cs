//                      Positive Integer Parser


// Today's challenge focuses on `int.TryParse()`**,** `out` **parameters, conditional logic, and unit testing**.

//                           Scenario

// You are developing an application that accepts a quantity from a text input. 
// Before using the quantity, the application must ensure that the input represents a valid positive integer.

//                          Requirements

// 1. Return `true` and assign the parsed integer to `value` when the input represents a positive integer.
// 2. Return `false` for zero, negative numbers, and values that cannot be parsed as integers.
// 3. Accept whitespace around an otherwise valid integer, such as `" 25 "`.
// 4. When parsing fails or the number is not positive, assign `0` to `value`.
// 5. Handle `null`, empty strings, and whitespace-only strings without throwing an exception.

public static class PositiveIntegerParser
{
    public static bool TryParsePositive(string input, out int value)
    {
       bool result = int.TryParse(input, out int output);

       if(output > 0)
        {
            value = output;
            return true;

        } else if (output == 0 || output < 0)
        {
            value = 0;
            return false;
        }

        value = 0;
        return result;

        
    }
}