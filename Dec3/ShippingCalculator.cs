//                                 Shipping Fee Calculator

// Today's challenge focuses on decimal arithmetic, method parameters, conditional logic, and unit testing.

//                                      Scenario

// You are implementing the shipping calculation for an online shopping application.
// The application charges customers based on their order subtotal and whether they choose express delivery.

//                                     Requirements

// 1. The order subtotal cannot be negative. If it is, throw ArgumentOutOfRangeException.
// 2. Standard shipping costs 5.00 when the order subtotal is below 50.00.
// 3. Standard shipping is free when the order subtotal is 50.00 or more.
// 4. Express delivery adds 8.00 to the applicable standard shipping fee.
// 5. Return the final shipping fee as a decimal. Do not modify the order subtotal.

public static class ShippingCalculator
{
    public static decimal CalculateShipping(
        decimal orderSubtotal,
        bool expressDelivery)
    {
        if(orderSubtotal < 0)
        {
            throw new ArgumentOutOfRangeException("orderSubtotal can not be negative");
        }
        decimal shippingFee = 5;

       if(orderSubtotal < 50 && !expressDelivery)
        {
            return shippingFee;

        } else if(orderSubtotal < 50 && expressDelivery)
        {
            shippingFee += 8;

            return shippingFee;
        }else if(orderSubtotal >= 50 && !expressDelivery)
        {
            shippingFee = 0;

            return shippingFee;

        } else if(orderSubtotal >= 50 && expressDelivery)
        {
            shippingFee = 0;
            shippingFee += 8;

            return shippingFee;
        }

        return shippingFee;

        throw new System.NotImplementedException();
    }
}
