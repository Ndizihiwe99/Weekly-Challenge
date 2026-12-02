//                   Acceptance checks

// Testing framework: xUnit 

// Write tests to verify these scenarios:

// | Test case                                | Expected behavior                        |
// | ---------------------------------        | --------------------------------         |
// | Create an item with stock `10`           | Stock is `10`                            |
// | Restock by `5`                           | Stock becomes `15`                       |
// | Remove `4` from stock `10`               | Returns `true`; stock becomes `6`        |
// | Remove `15` from stock `10`              | Returns `false`; stock remains `10`      |
// | Remove `0` or `-2`                       | Returns `false`; stock remains unchanged |
// | Create with `-1` stock or restock by `0` | Throws `ArgumentOutOfRangeException`     |

using Xunit;

public class InventoryItemTests
{
    private readonly InventoryItem item = new InventoryItem(initialStock: 10);
     
    [Fact]
    public void Restock_Test()
    {
        int result = item.Restock(5);
        Assert.Equal(15, result);  
    }

    [Fact]
    public void TryRemoveStock_Tests()
    {
        bool result = item.TryRemoveStock(4);
        Assert.True(result);
        item.TryRemoveStock(6);
    }

    [Fact]
    public void TryRemoveStock_Above_IntialStock_Tests()
    {
        bool result = item.TryRemoveStock(15);
        Assert.False(result);
    }

      [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void TryRemove_Negative_Stock_Above_IntialStock_Tests(int initialStock)
    {
        bool result = item.TryRemoveStock(initialStock);
        Assert.False(result);
    }

    [Fact]
    public void TryARestock_Invalid_Input()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => item.Restock(0));
    }

    [Fact]
    public void TryCreate_Invalid_Input()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new InventoryItem(-1));
    }

}