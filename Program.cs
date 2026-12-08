using System;

public interface IPaymentProcessor
{
    void ProcessPayment(double amount);
}

public class PaymentProcessor : IPaymentProcessor
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine("Total paid: Rs." + amount);
    }
}

public class Menu
{
    public double CoffeePrice { get; private set; }
    public double SandwichPrice { get; private set; }

    public void UpdatePrices(double coffeePrice, double sandwichPrice)
    {
        CoffeePrice = coffeePrice;
        SandwichPrice = sandwichPrice;
    }
}

public class CoffeeShop
{
    private readonly Menu _menu = new Menu();
    private readonly IPaymentProcessor _paymentProcessor = new PaymentProcessor();

    public void UpdateMenu(double coffeePrice, double sandwichPrice)
    {
        _menu.UpdatePrices(coffeePrice, sandwichPrice);
    }

    public double CalculateTotal(bool wantsCoffee, bool wantsSandwich)
    {
        double total = 0;
        if (wantsCoffee) total += _menu.CoffeePrice;
        if (wantsSandwich) total += _menu.SandwichPrice;
        return total;
    }

    public void ProcessOrder(string customerName, bool wantsCoffee, bool wantsSandwich)
    {
        int items = (wantsCoffee ? 1 : 0) + (wantsSandwich ? 1 : 0);
        double subtotal = CalculateTotal(wantsCoffee, wantsSandwich);
        double discount = subtotal > 800 ? subtotal * 0.10 : 0;   // v1.1: 10% above Rs. 800
        double total = subtotal - discount;
        Console.WriteLine($"Order for {customerName} | Items: {items} | Subtotal: Rs.{subtotal}");
        if (discount > 0)
            Console.WriteLine($"Loyalty discount (10%): -Rs.{discount}");
        _paymentProcessor.ProcessPayment(total);
    }
}

public class Program
{
    public static void Main()
    {
        CoffeeShop shop = new CoffeeShop();
        shop.UpdateMenu(350, 500);
        shop.ProcessOrder("Ahmed", true, true);
        shop.ProcessOrder("Rana", true, false);
    }
}
