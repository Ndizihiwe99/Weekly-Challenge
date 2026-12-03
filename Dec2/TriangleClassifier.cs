//                        Triangle Classifier



// Today's challenge focuses on **conditional logic, enums, 
// comparison operators, and boundary testing**.

//                            Scenario

//develop a geometry utility that determines the type 
// of a triangle based on the lengths of its three sides.



//                             Requirements

// 1. All three sides must be positive integers.

// 2. A valid triangle must satisfy the triangle inequality: 
//    the sum of any two sides must be strictly greater than the third side.

// 3. An equilateral triangle has all three sides equal.

// 4. An isosceles triangle has exactly two or more equal sides, 
//    provided it has not already been classified as equilateral.

// 5. A scalene triangle has three different side lengths. 
//    Invalid inputs must return `TriangleType.Invalid`.

public enum TriangleType
{
    Invalid,
    Equilateral,
    Isosceles,
    Scalene
}

public static class TriangleClassifier
{
    public static TriangleType Classify(int a, int b, int c)
    {
        if ( a <= 0 || b <= 0 || c <= 0 )
        {
            return TriangleType.Invalid;
        }

        if ((long)a + b <= c ||
            (long)a + c <= b ||
            (long)b + c <= a)
        {
            return TriangleType.Invalid;
        }

        if (a == b && b == c)
        {
            return TriangleType.Equilateral;
        } 
        
        if (a == c && a != b)
        {
            return TriangleType.Isosceles;
        }
        
        if (a != c && a != b)
        {
            return TriangleType.Scalene;
        }
        return TriangleType.Invalid;
        
    }
}