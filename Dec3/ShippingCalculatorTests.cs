// **Testing framework: xUnit**

// Write tests covering these scenarios:

// | Order subtotal | Express delivery | Expected shipping fee                |
// | -------        | -------          | ------------                         |
// | `30.00`        | `false`          | `5.00`                               |
// | `50.00`        | `false`          | `0.00`                               |
// | `30.00`        | `true`           | `13.00`                              |
// | `50.00`        | `true`           | `8.00`                               |
// | `-10.00`       | `false`          | Throws `ArgumentOutOfRangeException` |

using System.Formats.Asn1;
using Microsoft.VisualBasic;
using Xunit;

public class ShippingCalculatorTests
{
    [Fact]
    public void Shipping_BelowTest_Notexpress()
    {
        var result = ShippingCalculator.CalculateShipping(30, false);
        Assert.Equal(5, result);
    } 

    [Fact]
    public void Shipping_equal50Test_NotExpress()
    {
        var result = ShippingCalculator.CalculateShipping(50, false);
        Assert.Equal(0, result);
    } 

    [Fact]
    public void Shipping_below50Test_Express()
    {
        var result = ShippingCalculator.CalculateShipping(30, true);
        Assert.Equal(13, result);
    } 

    [Fact]
    public void Shipping_equal50Test_Express()
    {
        var result = ShippingCalculator.CalculateShipping(50, true);
        Assert.Equal(8, result);
    }

    [Fact]
   public void InvalidShipping()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ShippingCalculator.CalculateShipping(-10, false));
    }

}