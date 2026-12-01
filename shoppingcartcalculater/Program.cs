
using System.Globalization;

Console.WriteLine("Shopping Cart Calculator");

int itemCount;
while (true)
{
    Console.Write("How many items are you purchasing? ");
    if (int.TryParse(Console.ReadLine(), out itemCount) && itemCount > 0)
    {
        break;
    }

    Console.WriteLine("Please enter a whole number greater than zero.");
}

decimal subtotal = 0;
var currencyCulture = CultureInfo.GetCultureInfo("en-US");

for (int i = 1; i <= itemCount; i++)
{
    decimal price;
    while (true)
    {
        Console.Write($"Enter the price of item {i}: ");
        if (decimal.TryParse(Console.ReadLine(), NumberStyles.Currency, currencyCulture, out price) && price >= 0)
        {
            break;
        }

        Console.WriteLine("Please enter a valid, non-negative price.");
    }

    subtotal += price;
}

decimal discount = subtotal >= 100 ? subtotal * 0.10m : 0;
decimal total = subtotal - discount;

Console.WriteLine($"Subtotal: {subtotal.ToString("C", currencyCulture)}");
Console.WriteLine($"Discount: {discount.ToString("C", currencyCulture)}");
Console.WriteLine($"Total: {total.ToString("C", currencyCulture)}");
