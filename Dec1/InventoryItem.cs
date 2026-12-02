//                                  Inventory Stock Manager

// Today's challenge focuses on **classes, constructors, properties, encapsulation, validation, and state changes**.

//                                       Scenario 

// develop an inventory management system. Each product has a stock quantity. 
// The application must support adding stock and removing stock while preventing invalid operations.


//                                      Requirements

// 1. The constructor must accept an initial stock quantity greater than or equal to zero.
//    Negative initial stock must throw `ArgumentOutOfRangeException`.

// 2. `Restock(quantity)` must increase stock by the supplied quantity. 
//     A quantity less than or equal to zero must throw `ArgumentOutOfRangeException`.

// 3. `TryRemoveStock(quantity)` must return `true` and decrease stock when the 
//     requested quantity is positive and available.

// 4. If the requested removal quantity is zero, negative, 
//    or greater than the available stock, return `false` without changing the stock.

// 5. The `Stock` property must not be directly modifiable from outside the class.

public class InventoryItem
{
    public int Stock { get; private set; }

    public InventoryItem(int initialStock)
    {
        if(initialStock < 0)
        {
            throw new ArgumentOutOfRangeException("initial quantity can be zero");
        }
        Stock = initialStock;
        
    }

    public int Restock(int quantity)
    {
        if(quantity <= 0)
        {
            throw new ArgumentOutOfRangeException("quantity can not be zero");
        }

        int restockQuantity = quantity + Stock;
       return restockQuantity;
        
    }

    public bool TryRemoveStock(int quantity)
    {
        if(quantity >= 1 && quantity < Stock)
        {
            int removedStock = Stock - quantity;
            return true;
        }
        
        return false;
    }
}